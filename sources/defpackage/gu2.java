package defpackage;

import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gu2 implements RemoteCall, u53 {
    public final xt2 a;
    public ListenerHolder b;
    public boolean c = true;
    public final /* synthetic */ mu2 d;

    public gu2(mu2 mu2Var, ListenerHolder listenerHolder, xt2 xt2Var) {
        this.d = mu2Var;
        this.b = listenerHolder;
        this.a = xt2Var;
    }

    @Override // defpackage.u53
    public final synchronized ListenerHolder a() {
        return this.b;
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public final /* bridge */ /* synthetic */ void accept(Object obj, Object obj2) {
        ListenerHolder.ListenerKey listenerKey;
        boolean z;
        e73 e73Var = (e73) obj;
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        synchronized (this) {
            listenerKey = this.b.getListenerKey();
            z = this.c;
            this.b.clear();
        }
        if (listenerKey == null) {
            taskCompletionSource.setResult(Boolean.FALSE);
        } else {
            this.a.f(e73Var, listenerKey, z, taskCompletionSource);
        }
    }

    @Override // defpackage.u53
    public final void b() {
        ListenerHolder.ListenerKey<?> listenerKey;
        synchronized (this) {
            this.c = false;
            listenerKey = this.b.getListenerKey();
        }
        if (listenerKey != null) {
            this.d.doUnregisterEventListener(listenerKey, 2441);
        }
    }

    @Override // defpackage.u53
    public final synchronized void c(ListenerHolder listenerHolder) {
        ListenerHolder listenerHolder2 = this.b;
        if (listenerHolder2 != listenerHolder) {
            listenerHolder2.clear();
            this.b = listenerHolder;
        }
    }
}
