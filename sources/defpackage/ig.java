package defpackage;

import com.google.android.material.bottomappbar.BottomAppBar;
import com.google.android.material.floatingactionbutton.FloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ig extends ia3 {
    public final /* synthetic */ int e;
    public final /* synthetic */ BottomAppBar f;

    public ig(BottomAppBar bottomAppBar, int i) {
        this.f = bottomAppBar;
        this.e = i;
    }

    @Override // defpackage.ia3
    public final void e(FloatingActionButton floatingActionButton) {
        int i = BottomAppBar.v0;
        floatingActionButton.setTranslationX(this.f.C(this.e));
        floatingActionButton.l(new hg(), true);
    }
}
