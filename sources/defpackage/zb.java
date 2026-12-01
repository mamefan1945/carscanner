package defpackage;

import com.google.android.datatransport.cct.internal.LogEvent;
import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zb implements j81 {
    public static final zb a = new zb();
    public static final FieldDescriptor b = FieldDescriptor.of("eventTimeMs");
    public static final FieldDescriptor c = FieldDescriptor.of("eventCode");
    public static final FieldDescriptor d = FieldDescriptor.of("complianceData");
    public static final FieldDescriptor e = FieldDescriptor.of("eventUptimeMs");
    public static final FieldDescriptor f = FieldDescriptor.of("sourceExtension");
    public static final FieldDescriptor g = FieldDescriptor.of("sourceExtensionJsonProto3");
    public static final FieldDescriptor h = FieldDescriptor.of("timezoneOffsetSeconds");
    public static final FieldDescriptor i = FieldDescriptor.of("networkConnectionInfo");
    public static final FieldDescriptor j = FieldDescriptor.of("experimentIds");

    @Override // defpackage.d50
    public final void a(Object obj, Object obj2) {
        LogEvent logEvent = (LogEvent) obj;
        ObjectEncoderContext objectEncoderContext = (ObjectEncoderContext) obj2;
        objectEncoderContext.a(b, logEvent.getEventTimeMs());
        objectEncoderContext.d(c, logEvent.getEventCode());
        objectEncoderContext.d(d, logEvent.getComplianceData());
        objectEncoderContext.a(e, logEvent.getEventUptimeMs());
        objectEncoderContext.d(f, logEvent.getSourceExtension());
        objectEncoderContext.d(g, logEvent.getSourceExtensionJsonProto3());
        objectEncoderContext.a(h, logEvent.getTimezoneOffsetSeconds());
        objectEncoderContext.d(i, logEvent.getNetworkConnectionInfo());
        objectEncoderContext.d(j, logEvent.getExperimentIds());
    }
}
