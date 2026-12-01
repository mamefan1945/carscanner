package defpackage;

import androidx.activity.OnBackPressedCallback;
import androidx.navigation.NavController;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c31 extends OnBackPressedCallback {
    public final /* synthetic */ NavController a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public c31(NavController navController) {
        super(false);
        this.a = navController;
    }

    @Override // androidx.activity.OnBackPressedCallback
    public final void handleOnBackPressed() {
        this.a.popBackStack();
    }
}
