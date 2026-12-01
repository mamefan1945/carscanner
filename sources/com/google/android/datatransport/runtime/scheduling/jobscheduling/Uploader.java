package com.google.android.datatransport.runtime.scheduling.jobscheduling;

import android.content.Context;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;
import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.runtime.EncodedPayload;
import com.google.android.datatransport.runtime.EventInternal;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.backends.BackendRegistry;
import com.google.android.datatransport.runtime.backends.BackendRequest;
import com.google.android.datatransport.runtime.backends.BackendResponse;
import com.google.android.datatransport.runtime.backends.TransportBackend;
import com.google.android.datatransport.runtime.firebase.transport.ClientMetrics;
import com.google.android.datatransport.runtime.logging.Logging;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.Uploader;
import com.google.android.datatransport.runtime.scheduling.persistence.ClientHealthMetricsStore;
import com.google.android.datatransport.runtime.scheduling.persistence.EventStore;
import com.google.android.datatransport.runtime.scheduling.persistence.PersistedEvent;
import com.google.android.datatransport.runtime.synchronization.SynchronizationException;
import com.google.android.datatransport.runtime.synchronization.SynchronizationGuard;
import com.google.android.datatransport.runtime.time.Clock;
import defpackage.gx;
import defpackage.nj;
import defpackage.o2;
import defpackage.yn1;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Objects;
import java.util.concurrent.Executor;
import javax.inject.Inject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Uploader {
    public final Context a;
    public final BackendRegistry b;
    public final EventStore c;
    public final WorkScheduler d;
    public final Executor e;
    public final SynchronizationGuard f;
    public final Clock g;
    public final Clock h;
    public final ClientHealthMetricsStore i;

    @Inject
    public Uploader(Context context, BackendRegistry backendRegistry, EventStore eventStore, WorkScheduler workScheduler, Executor executor, SynchronizationGuard synchronizationGuard, Clock clock, Clock clock2, ClientHealthMetricsStore clientHealthMetricsStore) {
        this.a = context;
        this.b = backendRegistry;
        this.c = eventStore;
        this.d = workScheduler;
        this.e = executor;
        this.f = synchronizationGuard;
        this.g = clock;
        this.h = clock2;
        this.i = clientHealthMetricsStore;
    }

    public EventInternal createMetricsEvent(TransportBackend transportBackend, String str) {
        ClientHealthMetricsStore clientHealthMetricsStore = this.i;
        Objects.requireNonNull(clientHealthMetricsStore);
        return transportBackend.b(EventInternal.builder().setEventMillis(this.g.getTime()).setUptimeMillis(this.h.getTime()).setTransportName("GDT_CLIENT_METRICS").setPseudonymousId(str).setEncodedPayload(new EncodedPayload(Encoding.of("proto"), ((ClientMetrics) this.f.runCriticalSection(new o2(clientHealthMetricsStore, (byte) 16))).toByteArray())).build());
    }

    public BackendResponse logAndUpdateState(final TransportContext transportContext, int i) {
        SynchronizationGuard synchronizationGuard;
        WorkScheduler workScheduler;
        TransportBackend transportBackendA = this.b.a(transportContext.getBackendName());
        long jMax = 0;
        BackendResponse backendResponseOk = BackendResponse.ok(0L);
        while (true) {
            final byte b = 0;
            SynchronizationGuard.CriticalSection criticalSection = new SynchronizationGuard.CriticalSection(this) { // from class: t92
                public final /* synthetic */ Uploader b;

                {
                    this.b = this;
                }

                @Override // com.google.android.datatransport.runtime.synchronization.SynchronizationGuard.CriticalSection
                public final Object b() {
                    byte b2 = b;
                    TransportContext transportContext2 = transportContext;
                    Uploader uploader = this.b;
                    switch (b2) {
                        case 0:
                            return Boolean.valueOf(uploader.c.hasPendingEventsFor(transportContext2));
                        default:
                            return uploader.c.loadBatch(transportContext2);
                    }
                }
            };
            synchronizationGuard = this.f;
            boolean zBooleanValue = ((Boolean) synchronizationGuard.runCriticalSection(criticalSection)).booleanValue();
            workScheduler = this.d;
            final byte b2 = 1;
            if (!zBooleanValue) {
                break;
            }
            Iterable<PersistedEvent> iterable = (Iterable) synchronizationGuard.runCriticalSection(new SynchronizationGuard.CriticalSection(this) { // from class: t92
                public final /* synthetic */ Uploader b;

                {
                    this.b = this;
                }

                @Override // com.google.android.datatransport.runtime.synchronization.SynchronizationGuard.CriticalSection
                public final Object b() {
                    byte b3 = b2;
                    TransportContext transportContext2 = transportContext;
                    Uploader uploader = this.b;
                    switch (b3) {
                        case 0:
                            return Boolean.valueOf(uploader.c.hasPendingEventsFor(transportContext2));
                        default:
                            return uploader.c.loadBatch(transportContext2);
                    }
                }
            });
            ArrayList arrayList = new ArrayList();
            if (!iterable.iterator().hasNext()) {
                return backendResponseOk;
            }
            if (transportBackendA == null) {
                Logging.d("Uploader", "Unknown backend for %s, deleting event batch for it...", transportContext);
                backendResponseOk = BackendResponse.fatalError();
            } else {
                ArrayList arrayList2 = new ArrayList();
                String pseudonymousId = ((PersistedEvent) iterable.iterator().next()).getEvent().getPseudonymousId();
                for (PersistedEvent persistedEvent : iterable) {
                    EventInternal event = persistedEvent.getEvent();
                    if (Objects.equals(pseudonymousId, event.getPseudonymousId())) {
                        arrayList2.add(event);
                        arrayList.add(persistedEvent);
                    }
                }
                if (transportContext.shouldUploadClientHealthMetrics()) {
                    arrayList2.add(createMetricsEvent(transportBackendA, pseudonymousId));
                }
                backendResponseOk = transportBackendA.a(BackendRequest.builder().setEvents(arrayList2).setExtras(transportContext.getExtras()).build());
            }
            if (backendResponseOk.getStatus() == BackendResponse.Status.TRANSIENT_ERROR) {
                synchronizationGuard.runCriticalSection(new gx((Object) this, (Object) arrayList, transportContext, (byte) 9));
                workScheduler.schedule(transportContext, i + 1, true);
                return backendResponseOk;
            }
            synchronizationGuard.runCriticalSection(new nj(this, arrayList, (byte) 4));
            if (backendResponseOk.getStatus() == BackendResponse.Status.OK) {
                jMax = Math.max(0L, backendResponseOk.getNextRequestWaitMillis());
                if (!transportContext.shouldUploadClientHealthMetrics()) {
                    break;
                }
                synchronizationGuard.runCriticalSection(new o2(this, (byte) 17));
                break;
            }
            if (backendResponseOk.getStatus() == BackendResponse.Status.INVALID_PAYLOAD) {
                HashMap map = new HashMap();
                int size = arrayList.size();
                int i2 = 0;
                while (i2 < size) {
                    Object obj = arrayList.get(i2);
                    i2++;
                    String transportName = ((PersistedEvent) obj).getEvent().getTransportName();
                    if (map.containsKey(transportName)) {
                        map.put(transportName, Integer.valueOf(((Integer) map.get(transportName)).intValue() + 1));
                    } else {
                        map.put(transportName, 1);
                    }
                }
                synchronizationGuard.runCriticalSection(new nj(this, map, (byte) 5));
            }
        }
        synchronizationGuard.runCriticalSection(new yn1(jMax, this, transportContext));
        if (this.c.hasPendingEventsFor(transportContext)) {
            workScheduler.schedule(transportContext, i, true);
        }
        return backendResponseOk;
    }

    public void upload(final TransportContext transportContext, final int i, final Runnable runnable) {
        this.e.execute(new Runnable() { // from class: s92
            @Override // java.lang.Runnable
            public final void run() {
                final TransportContext transportContext2 = transportContext;
                final int i2 = i;
                Runnable runnable2 = runnable;
                final Uploader uploader = this.a;
                SynchronizationGuard synchronizationGuard = uploader.f;
                try {
                    EventStore eventStore = uploader.c;
                    Objects.requireNonNull(eventStore);
                    synchronizationGuard.runCriticalSection(new o2(eventStore, (byte) 18));
                    NetworkInfo activeNetworkInfo = ((ConnectivityManager) uploader.a.getSystemService("connectivity")).getActiveNetworkInfo();
                    if (activeNetworkInfo == null || !activeNetworkInfo.isConnected()) {
                        synchronizationGuard.runCriticalSection(new SynchronizationGuard.CriticalSection() { // from class: r92
                            @Override // com.google.android.datatransport.runtime.synchronization.SynchronizationGuard.CriticalSection
                            public final Object b() {
                                uploader.d.schedule(transportContext2, i2 + 1);
                                return null;
                            }
                        });
                    } else {
                        uploader.logAndUpdateState(transportContext2, i2);
                    }
                } catch (SynchronizationException unused) {
                    uploader.d.schedule(transportContext2, i2 + 1);
                } finally {
                    runnable2.run();
                }
            }
        });
    }
}
