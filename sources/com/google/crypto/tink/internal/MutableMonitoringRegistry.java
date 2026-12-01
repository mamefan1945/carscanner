package com.google.crypto.tink.internal;

import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MutableMonitoringRegistry {
    public static final MutableMonitoringRegistry b = new MutableMonitoringRegistry();
    public static final d c = new d();
    public final AtomicReference a = new AtomicReference();

    public static MutableMonitoringRegistry globalInstance() {
        return b;
    }

    public synchronized void clear() {
        this.a.set(null);
    }

    public MonitoringClient getMonitoringClient() {
        MonitoringClient monitoringClient = (MonitoringClient) this.a.get();
        return monitoringClient == null ? c : monitoringClient;
    }

    public synchronized void registerMonitoringClient(MonitoringClient monitoringClient) {
        if (this.a.get() != null) {
            throw new IllegalStateException("a monitoring client has already been registered");
        }
        this.a.set(monitoringClient);
    }
}
