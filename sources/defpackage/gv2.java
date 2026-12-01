package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.location.DeviceOrientationRequest;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class gv2 implements RemoteCall {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ListenerHolder b;
    public final /* synthetic */ DeviceOrientationRequest c;

    public /* synthetic */ gv2(ListenerHolder listenerHolder, DeviceOrientationRequest deviceOrientationRequest, byte b) {
        this.a = b;
        this.b = listenerHolder;
        this.c = deviceOrientationRequest;
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public final /* synthetic */ void accept(Object obj, Object obj2) {
        byte b = this.a;
        DeviceOrientationRequest deviceOrientationRequest = this.c;
        ListenerHolder listenerHolder = this.b;
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        e73 e73Var = (e73) obj;
        switch (b) {
            case 0:
                Api.ClientKey clientKey = mu2.k;
                e73Var.n(listenerHolder, deviceOrientationRequest, taskCompletionSource);
                break;
            default:
                e73Var.n(listenerHolder, deviceOrientationRequest, taskCompletionSource);
                break;
        }
    }
}
