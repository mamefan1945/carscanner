package androidx.appcompat.widget;

import android.os.Build;
import android.text.TextUtils;
import android.view.View;
import defpackage.v32;
import defpackage.x32;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class TooltipCompat {
    private TooltipCompat() {
    }

    public static void setTooltipText(View view, CharSequence charSequence) {
        if (Build.VERSION.SDK_INT >= 26) {
            v32.a(view, charSequence);
            return;
        }
        x32 x32Var = x32.k;
        if (x32Var != null && x32Var.a == view) {
            x32.b(null);
        }
        if (!TextUtils.isEmpty(charSequence)) {
            new x32(view, charSequence);
            return;
        }
        x32 x32Var2 = x32.l;
        if (x32Var2 != null && x32Var2.a == view) {
            x32Var2.a();
        }
        view.setOnLongClickListener(null);
        view.setLongClickable(false);
        view.setOnHoverListener(null);
    }
}
