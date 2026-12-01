package com.google.android.material.bottomsheet;

import android.view.View;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.WindowInsetsCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements OnApplyWindowInsetsListener {
    public final /* synthetic */ BottomSheetDialog a;

    public a(BottomSheetDialog bottomSheetDialog) {
        this.a = bottomSheetDialog;
    }

    @Override // androidx.core.view.OnApplyWindowInsetsListener
    public final WindowInsetsCompat onApplyWindowInsets(View view, WindowInsetsCompat windowInsetsCompat) {
        BottomSheetDialog bottomSheetDialog = this.a;
        c cVar = bottomSheetDialog.l;
        if (cVar != null) {
            bottomSheetDialog.d.removeBottomSheetCallback(cVar);
        }
        if (windowInsetsCompat != null) {
            c cVar2 = new c(bottomSheetDialog.g, windowInsetsCompat);
            bottomSheetDialog.l = cVar2;
            cVar2.c(bottomSheetDialog.getWindow());
            bottomSheetDialog.d.addBottomSheetCallback(bottomSheetDialog.l);
        }
        return windowInsetsCompat;
    }
}
