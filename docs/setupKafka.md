## Bước 1 — Cài Strimzi Operator

```bash
kubectl create namespace kafka
kubectl apply -n kafka -f https://strimzi.io/install/latest?namespace=kafka
```

## Bước 2 — Apply Kafka

```bash
cd K8S
kubectl apply -f kafka.yaml
kubectl apply -f kafka-nodepool.yaml

```

## Apply Kafka UI

```bash
kubectl apply -f kafka-ui.yaml
kubectl apply -f kafka-ui-service.yaml
```


## CONTROL

1. Kafka UI
2. KafkaNodePool (Kafka brokers)
3. Chờ pod Kafka biến mất
4. Entity Operator (tự dừng theo Kafka)
5. Cuối cùng (tuỳ chọn) Strimzi Operator

### Bật /tắt Kafka UI

```bash
kubectl scale deployment kafka-ui --replicas=0 -n kafka
kubectl scale deployment kafka-ui --replicas=1 -n kafka
```
