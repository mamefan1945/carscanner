package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yq2 implements u53, RemoteCall {
    public final /* synthetic */ byte a;
    public ListenerHolder b;

    public /* synthetic */ yq2(ListenerHolder listenerHolder, byte b) {
        this.a = b;
        this.b = listenerHolder;
    }

    @Override // defpackage.u53
    public synchronized ListenerHolder a() {
        return this.b;
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public /* synthetic */ void accept(Object obj, Object obj2) {
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        e73 e73Var = (e73) obj;
        switch (this.a) {
            case 1:
                Api.ClientKey clientKey = mu2.k;
                ListenerHolder.ListenerKey listenerKey = this.b.getListenerKey();
                if (listenerKey != null) {
                    e73Var.o(listenerKey, taskCompletionSource);
                }
                break;
            default:
                ListenerHolder.ListenerKey listenerKey2 = this.b.getListenerKey();
                if (listenerKey2 != null) {
                    e73Var.o(listenerKey2, taskCompletionSource);
                }
                break;
        }
    }

    @Override // defpackage.u53
    public synchronized void c(ListenerHolder listenerHolder) {
        ListenerHolder listenerHolder2 = this.b;
        if (listenerHolder2 != listenerHolder) {
            listenerHolder2.clear();
            this.b = listenerHolder;
        }
    }

    @Override // defpackage.u53
    public void b() {
    }
}
