package defpackage;

import android.app.PendingIntent;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class az2 implements RemoteCall {
    public final /* synthetic */ byte a;
    public final /* synthetic */ PendingIntent b;

    public /* synthetic */ az2(PendingIntent pendingIntent, byte b) {
        this.a = b;
        this.b = pendingIntent;
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public final void accept(Object obj, Object obj2) {
        byte b = this.a;
        PendingIntent pendingIntent = this.b;
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        e73 e73Var = (e73) obj;
        switch (b) {
            case 0:
                Api.ClientKey clientKey = mu2.k;
                e73Var.z(pendingIntent, taskCompletionSource);
                break;
            default:
                e03.h(pendingIntent, "PendingIntent can not be null.");
                e73Var.q(new w83(null, pendingIntent, ""), taskCompletionSource);
                break;
        }
    }
}
