package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.location.LocationRequest;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class sx2 implements RemoteCall {
    public final /* synthetic */ byte a;
    public final /* synthetic */ gu2 b;
    public final /* synthetic */ LocationRequest c;

    public /* synthetic */ sx2(gu2 gu2Var, LocationRequest locationRequest, byte b) {
        this.a = b;
        this.b = gu2Var;
        this.c = locationRequest;
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public final /* synthetic */ void accept(Object obj, Object obj2) {
        byte b = this.a;
        LocationRequest locationRequest = this.c;
        gu2 gu2Var = this.b;
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        e73 e73Var = (e73) obj;
        switch (b) {
            case 0:
                Api.ClientKey clientKey = mu2.k;
                e73Var.u(gu2Var, locationRequest, taskCompletionSource);
                break;
            default:
                Api.ClientKey clientKey2 = mu2.k;
                e73Var.v(gu2Var, locationRequest, taskCompletionSource);
                break;
        }
    }
}
