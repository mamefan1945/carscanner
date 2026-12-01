package defpackage;

import android.os.Bundle;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.FragmentResultListener;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.n;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uc0 implements n {
    public final /* synthetic */ String a;
    public final /* synthetic */ FragmentResultListener b;
    public final /* synthetic */ Lifecycle c;
    public final /* synthetic */ FragmentManager d;

    public uc0(FragmentManager fragmentManager, String str, FragmentResultListener fragmentResultListener, Lifecycle lifecycle) {
        this.d = fragmentManager;
        this.a = str;
        this.b = fragmentResultListener;
        this.c = lifecycle;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        Bundle bundle;
        Lifecycle.Event event2 = Lifecycle.Event.ON_START;
        FragmentManager fragmentManager = this.d;
        String str = this.a;
        if (event == event2 && (bundle = (Bundle) fragmentManager.m.get(str)) != null) {
            this.b.onFragmentResult(str, bundle);
            fragmentManager.clearFragmentResult(str);
        }
        if (event == Lifecycle.Event.ON_DESTROY) {
            this.c.removeObserver(this);
            fragmentManager.n.remove(str);
        }
    }
}
