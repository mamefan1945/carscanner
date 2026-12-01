package defpackage;

import com.google.android.datatransport.cct.internal.AndroidClientInfo;
import com.google.android.datatransport.cct.internal.BatchedLogRequest;
import com.google.android.datatransport.cct.internal.ClientInfo;
import com.google.android.datatransport.cct.internal.ComplianceData;
import com.google.android.datatransport.cct.internal.ExperimentIds;
import com.google.android.datatransport.cct.internal.ExternalPRequestContext;
import com.google.android.datatransport.cct.internal.ExternalPrivacyContext;
import com.google.android.datatransport.cct.internal.LogEvent;
import com.google.android.datatransport.cct.internal.LogRequest;
import com.google.android.datatransport.cct.internal.NetworkConnectionInfo;
import com.google.android.datatransport.cct.internal.a;
import com.google.android.datatransport.cct.internal.b;
import com.google.android.datatransport.cct.internal.c;
import com.google.android.datatransport.cct.internal.f;
import com.google.android.datatransport.cct.internal.h;
import com.google.android.datatransport.cct.internal.o;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bc implements rq {
    public static final int CODEGEN_VERSION = 2;
    public static final rq CONFIG = new bc();

    @Override // defpackage.rq
    public final void a(e50 e50Var) {
        vb vbVar = vb.a;
        e50Var.b(BatchedLogRequest.class, vbVar);
        e50Var.b(fd.class, vbVar);
        ac acVar = ac.a;
        e50Var.b(LogRequest.class, acVar);
        e50Var.b(pd.class, acVar);
        a aVar = a.a;
        e50Var.b(ClientInfo.class, aVar);
        e50Var.b(f.class, aVar);
        ub ubVar = ub.a;
        e50Var.b(AndroidClientInfo.class, ubVar);
        e50Var.b(dd.class, ubVar);
        zb zbVar = zb.a;
        e50Var.b(LogEvent.class, zbVar);
        e50Var.b(od.class, zbVar);
        b bVar = b.a;
        e50Var.b(ComplianceData.class, bVar);
        e50Var.b(h.class, bVar);
        yb ybVar = yb.a;
        e50Var.b(ExternalPrivacyContext.class, ybVar);
        e50Var.b(nd.class, ybVar);
        xb xbVar = xb.a;
        e50Var.b(ExternalPRequestContext.class, xbVar);
        e50Var.b(md.class, xbVar);
        c cVar = c.a;
        e50Var.b(NetworkConnectionInfo.class, cVar);
        e50Var.b(o.class, cVar);
        wb wbVar = wb.a;
        e50Var.b(ExperimentIds.class, wbVar);
        e50Var.b(ld.class, wbVar);
    }
}
