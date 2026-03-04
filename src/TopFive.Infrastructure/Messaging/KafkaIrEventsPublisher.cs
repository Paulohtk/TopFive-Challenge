using System.Text.Json;
using Confluent.Kafka;
using TopFive.Application.Abstractions.Messaging;
using TopFive.Application.Messages;

namespace TopFive.Infrastructure.Messaging;

public sealed class KafkaIrEventsPublisher : IIrEventsPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly string _topic;

    public KafkaIrEventsPublisher(ProducerConfig config, string topic)
    {
        _producer = new ProducerBuilder<string, string>(config).Build();
        _topic = topic;
    }

    public async Task PublishIrDedoDuroAsync(IrDedoDuroMessage msg, CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(new
        {
            tipo = "IR_DEDO_DURO",
            clienteId = msg.ClienteId,
            cpf = msg.Cpf,
            ticker = msg.Ticker,
            tipoOperacao = "COMPRA",
            quantidade = msg.Quantidade,
            precoUnitario = msg.PrecoUnitario,
            valorOperacao = msg.ValorOperacao,
            aliquota = msg.Aliquota,
            valorIR = msg.ValorIR,
            dataOperacao = msg.DataOperacao
        });

        var key = $"{msg.ClienteId}:{msg.Ticker}:{msg.DataOperacao:yyyyMMddHHmmss}";

        await _producer.ProduceAsync(_topic, new Message<string, string>
        {
            Key = key,
            Value = payload
        });
    }

    public async Task PublishIrVendaAsync(IrVendaMessage msg, CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(new
        {
            tipo = "IR_DEDO_DURO",
            clienteId = msg.ClienteId,
            cpf = msg.Cpf,
            mesReferencia = msg.MesReferencia,
            totalVendaMes = msg.TotalVendasMes,
            lucroLiquido = msg.LucroLiquido,
            aliquota = msg.Aliquota,
            valorIr = msg.ValorIR,
        });

        var key = $"{msg.ClienteId}{msg.DataCalculo:yyyyMMddHHmmss}";

        await _producer.ProduceAsync(_topic, new Message<string, string>
        {
            Key = key,
            Value = payload
        });
    }

    public void Dispose() => _producer.Dispose();
}