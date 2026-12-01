package defpackage;

import android.os.Handler;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.n;
import androidx.viewpager2.adapter.a;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nd0 implements n {
    public final /* synthetic */ Handler a;
    public final /* synthetic */ a b;

    public nd0(Handler handler, a aVar) {
        this.a = handler;
        this.b = aVar;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        if (event == Lifecycle.Event.ON_DESTROY) {
            this.a.removeCallbacks(this.b);
            lifecycleOwner.getLifecycle().removeObserver(this);
        }
    }
}
