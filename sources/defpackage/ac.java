package defpackage;

import com.google.android.datatransport.cct.internal.LogRequest;
import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ac implements j81 {
    public static final ac a = new ac();
    public static final FieldDescriptor b = FieldDescriptor.of("requestTimeMs");
    public static final FieldDescriptor c = FieldDescriptor.of("requestUptimeMs");
    public static final FieldDescriptor d = FieldDescriptor.of("clientInfo");
    public static final FieldDescriptor e = FieldDescriptor.of("logSource");
    public static final FieldDescriptor f = FieldDescriptor.of("logSourceName");
    public static final FieldDescriptor g = FieldDescriptor.of("logEvent");
    public static final FieldDescriptor h = FieldDescriptor.of("qosTier");

    @Override // defpackage.d50
    public final void a(Object obj, Object obj2) {
        LogRequest logRequest = (LogRequest) obj;
        ObjectEncoderContext objectEncoderContext = (ObjectEncoderContext) obj2;
        objectEncoderContext.a(b, logRequest.getRequestTimeMs());
        objectEncoderContext.a(c, logRequest.getRequestUptimeMs());
        objectEncoderContext.d(d, logRequest.getClientInfo());
        objectEncoderContext.d(e, logRequest.getLogSource());
        objectEncoderContext.d(f, logRequest.getLogSourceName());
        objectEncoderContext.d(g, logRequest.getLogEvents());
        objectEncoderContext.d(h, logRequest.getQosTier());
    }
}
