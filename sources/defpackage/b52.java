package defpackage;

import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.Event;
import com.google.android.datatransport.EventContext;
import com.google.android.datatransport.Transport;
import com.google.android.datatransport.runtime.EncodedPayload;
import com.google.android.datatransport.runtime.EventInternal;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.TransportRuntime;
import com.google.android.datatransport.runtime.scheduling.Scheduler;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b52 implements Transport {
    public final TransportContext a;
    public final Encoding b;
    public final TransportRuntime c;

    public b52(TransportContext transportContext, Encoding encoding, gy2 gy2Var, TransportRuntime transportRuntime) {
        this.a = transportContext;
        this.b = encoding;
        this.c = transportRuntime;
    }

    @Override // com.google.android.datatransport.Transport
    public final void a(Event event) {
        my1 my1Var = new my1((byte) 13);
        TransportContext transportContext = this.a;
        if (transportContext == null) {
            cs.h("Null transportContext");
            return;
        }
        if (event == null) {
            cs.h("Null event");
            return;
        }
        Encoding encoding = this.b;
        if (encoding == null) {
            cs.h("Null encoding");
            return;
        }
        TransportRuntime transportRuntime = this.c;
        Scheduler scheduler = transportRuntime.c;
        TransportContext transportContextWithPriority = transportContext.withPriority(event.getPriority());
        EventInternal.Builder code = EventInternal.builder().setEventMillis(transportRuntime.a.getTime()).setUptimeMillis(transportRuntime.b.getTime()).setTransportName("PLAY_BILLING_LIBRARY").setEncodedPayload(new EncodedPayload(encoding, ((nf3) event.getPayload()).b())).setCode(event.getCode());
        if (event.getProductData() != null && event.getProductData().getProductId() != null) {
            code.setProductId(event.getProductData().getProductId());
        }
        if (event.getEventContext() != null) {
            EventContext eventContext = event.getEventContext();
            if (eventContext.getPseudonymousId() != null) {
                code.setPseudonymousId(eventContext.getPseudonymousId());
            }
            if (eventContext.getExperimentIdsClear() != null) {
                code.setExperimentIdsClear(eventContext.getExperimentIdsClear());
            }
            if (eventContext.getExperimentIdsEncrypted() != null) {
                code.setExperimentIdsEncrypted(eventContext.getExperimentIdsEncrypted());
            }
        }
        scheduler.schedule(transportContextWithPriority, code.build(), my1Var);
    }
}
