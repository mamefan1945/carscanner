package com.google.android.datatransport.cct.internal;

import com.google.firebase.encoders.DataEncoder;
import com.google.firebase.encoders.annotations.Encodable;
import defpackage.bc;
import defpackage.fd;
import defpackage.gv0;
import defpackage.xn0;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Encodable
public abstract class BatchedLogRequest {
    public static BatchedLogRequest create(List<LogRequest> list) {
        return new fd(list);
    }

    public static DataEncoder createDataEncoder() {
        xn0 xn0Var = new xn0();
        bc.CONFIG.a(xn0Var);
        xn0Var.d = true;
        return new gv0((Object) xn0Var, (byte) 21);
    }

    @Encodable.Field
    public abstract List<LogRequest> getLogRequests();
}
