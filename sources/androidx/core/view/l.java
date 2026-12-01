package androidx.core.view;

import android.view.View;
import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import defpackage.rf2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class l extends rf2 {
    public static final WindowInsetsCompat w = WindowInsetsCompat.toWindowInsetsCompat(WindowInsets.CONSUMED);

    public l(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat, windowInsets);
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public Insets j(int i) {
        return Insets.toCompatInsets(this.c.getInsets(o.a(i)));
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public Insets k(int i) {
        return Insets.toCompatInsets(this.c.getInsetsIgnoringVisibility(o.a(i)));
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public boolean x(int i) {
        return this.c.isVisible(o.a(i));
    }

    public l(WindowInsetsCompat windowInsetsCompat, l lVar) {
        super(windowInsetsCompat, lVar);
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public final void d(View view) {
    }
}
