package defpackage;

import android.view.View;
import android.view.WindowInsets;
import android.view.WindowInsetsController;
import androidx.core.view.WindowInsetsControllerCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class qb2 {
    public static WindowInsets a(View view, WindowInsets windowInsets) {
        return view.dispatchApplyWindowInsets(windowInsets);
    }

    public static int b(View view) {
        return view.getImportantForContentCapture();
    }

    public static CharSequence c(View view) {
        return view.getStateDescription();
    }

    public static WindowInsetsControllerCompat d(View view) {
        WindowInsetsController windowInsetsController = view.getWindowInsetsController();
        if (windowInsetsController != null) {
            return WindowInsetsControllerCompat.toWindowInsetsControllerCompat(windowInsetsController);
        }
        return null;
    }

    public static boolean e(View view) {
        return view.isImportantForContentCapture();
    }

    public static void f(View view, int i) {
        view.setImportantForContentCapture(i);
    }

    public static void g(View view, CharSequence charSequence) {
        view.setStateDescription(charSequence);
    }
}
