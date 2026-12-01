package defpackage;

import com.google.android.datatransport.runtime.ProtoEncoderDoNotUse;
import com.google.android.datatransport.runtime.firebase.transport.ClientMetrics;
import com.google.android.datatransport.runtime.firebase.transport.GlobalMetrics;
import com.google.android.datatransport.runtime.firebase.transport.LogEventDropped;
import com.google.android.datatransport.runtime.firebase.transport.LogSourceMetrics;
import com.google.android.datatransport.runtime.firebase.transport.StorageMetrics;
import com.google.android.datatransport.runtime.firebase.transport.TimeWindow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zc implements rq {
    public static final int CODEGEN_VERSION = 2;
    public static final rq CONFIG = new zc();

    @Override // defpackage.rq
    public final void a(e50 e50Var) {
        e50Var.b(ProtoEncoderDoNotUse.class, wc.a);
        e50Var.b(ClientMetrics.class, sc.a);
        e50Var.b(TimeWindow.class, yc.a);
        e50Var.b(LogSourceMetrics.class, vc.a);
        e50Var.b(LogEventDropped.class, uc.a);
        e50Var.b(GlobalMetrics.class, tc.a);
        e50Var.b(StorageMetrics.class, xc.a);
    }
}
