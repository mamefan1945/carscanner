package androidx.fragment.app;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class i implements Runnable {
    public final /* synthetic */ Fragment a;

    public /* synthetic */ i(Fragment fragment) {
        this.a = fragment;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Fragment fragment = this.a;
        d0 d0Var = fragment.mViewLifecycleOwner;
        d0Var.f.a(fragment.mSavedViewRegistryState);
        fragment.mSavedViewRegistryState = null;
    }
}
