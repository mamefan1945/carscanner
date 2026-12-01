package defpackage;

import androidx.fragment.app.Fragment;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ic0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Fragment b;

    public /* synthetic */ ic0(Fragment fragment, byte b) {
        this.a = b;
        this.b = fragment;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Fragment fragment = this.b;
        switch (b) {
            case 0:
                fragment.startPostponedEnterTransition();
                break;
            default:
                fragment.callStartTransitionListener(false);
                break;
        }
    }
}
