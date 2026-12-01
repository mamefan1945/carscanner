package defpackage;

import com.google.android.gms.common.api.internal.ListenerHolder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t53 extends al3 {
    public ListenerHolder c;

    public final synchronized void a() {
        this.c.clear();
    }

    public final synchronized void k1(ListenerHolder listenerHolder) {
        ListenerHolder listenerHolder2 = this.c;
        if (listenerHolder2 != listenerHolder) {
            listenerHolder2.clear();
            this.c = listenerHolder;
        }
    }
}
