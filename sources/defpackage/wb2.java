package defpackage;

import android.view.View;
import android.view.WindowInsets;
import androidx.core.view.ViewGroupCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class wb2 implements View.OnApplyWindowInsetsListener {
    @Override // android.view.View.OnApplyWindowInsetsListener
    public final WindowInsets onApplyWindowInsets(View view, WindowInsets windowInsets) {
        ViewGroupCompat.a(view, windowInsets);
        return ViewGroupCompat.a;
    }
}
