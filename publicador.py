import paho.mqtt.client as mqtt
import json
import random
import time

# ================= CONFIGURAÇÕES =================
broker = "broker.hivemq.com"
porta = 1883
topico = "aula/mqtt"

# ================= CLIENTE MQTT =================
cliente = mqtt.Client()
cliente.connect(broker, porta, 60)

# ================= VARIÁVEIS =================
contador = 0

#============== INFORMAÇÕES AO USUÁRIO =================
print("Enviando dados para o broker MQTT...")
print("Pressione Ctrl + C para encerrar.\n")

# ================= LOOP PRINCIPAL =================
try:
    while True:
        contador += 1

        temperatura = random.randint(20, 35)

        # Terceiro parâmetro: valor aleatório entre 100 e 230
        novo_sinal = random.randint(100, 230)

        dados = {
            "contador": contador,
            "temperatura": temperatura,
            "novo_sinal": novo_sinal
        }

        mensagem = json.dumps(dados)
        cliente.publish(topico, mensagem)
        print(f"Mensagem enviada: {mensagem}")

        time.sleep(2)

except KeyboardInterrupt:
    print("\nPrograma encerrado pelo usuário.")
    cliente.disconnect()
