using System.Text;
using MQTTnet;
using MQTTnet.Client;
using Newtonsoft.Json;

namespace Assinante;

public partial class Form1 : Form
{
    private IMqttClient? clienteMqtt;

    public Form1()
    {
        InitializeComponent();
    }

    private async void BtnConectar_Click(object sender, EventArgs e)
    {
        // Cria o cliente MQTT
        var fabrica = new MqttFactory();
        clienteMqtt = fabrica.CreateMqttClient();

        // Evento que recebe mensagens
        clienteMqtt.ApplicationMessageReceivedAsync += eMensagem =>
        {
            // Converte mensagem para texto
            string mensagem = Encoding.UTF8.GetString(eMensagem.ApplicationMessage.Payload);

            // Converte JSON para objeto
            DadosMqtt? dados = JsonConvert.DeserializeObject<DadosMqtt>(mensagem);
            if (dados == null) return Task.CompletedTask;

            // Atualiza tela
            Invoke((MethodInvoker)delegate
            {
                lblContador.Text = dados.contador.ToString();
                lblTemperatura.Text = dados.temperatura.ToString();
                lblNovoSinal.Text = dados.novo_sinal.ToString();

                // Adiciona ao histórico com horário
                string hora = DateTime.Now.ToString("HH:mm:ss");
                string entrada = $"[{hora}]  Contador: {dados.contador,-6} Temp: {dados.temperatura,-5} Sinal: {dados.novo_sinal}";
                listBoxHistorico.Items.Insert(0, entrada);

                // Limita o histórico a 200 registros
                if (listBoxHistorico.Items.Count > 200)
                    listBoxHistorico.Items.RemoveAt(listBoxHistorico.Items.Count - 1);
            });

            return Task.CompletedTask;
        };

        // Configuração de conexão
        var opcoes = new MqttClientOptionsBuilder()
            .WithTcpServer(txtBroker.Text, int.Parse(txtPorta.Text))
            .Build();

        // Conecta
        await clienteMqtt.ConnectAsync(opcoes);

        // Assina o tópico
        await clienteMqtt.SubscribeAsync(txtTopico.Text);
    }

    private async void BtnDesconectar_Click(object sender, EventArgs e)
    {
        if (clienteMqtt != null && clienteMqtt.IsConnected)
            await clienteMqtt.DisconnectAsync();
    }

    private void BtnLimparHistorico_Click(object sender, EventArgs e)
    {
        listBoxHistorico.Items.Clear();
    }
}
