package defpackage;

import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.n;
import androidx.viewpager2.adapter.c;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rd0 implements n {
    public final /* synthetic */ c a;

    public rd0(c cVar) {
        this.a = cVar;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        this.a.b(false);
    }
}
