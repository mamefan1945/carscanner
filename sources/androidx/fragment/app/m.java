package androidx.fragment.app;

import androidx.arch.core.util.Function;
import defpackage.q3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m implements Function {
    public final /* synthetic */ Fragment a;

    public m(Fragment fragment) {
        this.a = fragment;
    }

    @Override // androidx.arch.core.util.Function
    public final Object apply(Object obj) {
        Fragment fragment = this.a;
        Object obj2 = fragment.mHost;
        return obj2 instanceof q3 ? ((q3) obj2).getActivityResultRegistry() : fragment.requireActivity().getActivityResultRegistry();
    }
}
