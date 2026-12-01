package defpackage;

import android.os.Bundle;
import androidx.fragment.app.FragmentResultListener;
import androidx.lifecycle.Lifecycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zc0 implements FragmentResultListener {
    public final Lifecycle a;
    public final FragmentResultListener b;
    public final uc0 c;

    public zc0(Lifecycle lifecycle, FragmentResultListener fragmentResultListener, uc0 uc0Var) {
        this.a = lifecycle;
        this.b = fragmentResultListener;
        this.c = uc0Var;
    }

    @Override // androidx.fragment.app.FragmentResultListener
    public final void onFragmentResult(String str, Bundle bundle) {
        this.b.onFragmentResult(str, bundle);
    }
}
