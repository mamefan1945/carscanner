package defpackage;

import android.graphics.Rect;
import android.os.Build;
import android.view.View;
import android.view.WindowInsets;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.WindowInsetsCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class kb2 {
    public static void a(WindowInsets windowInsets, View view) {
        View.OnApplyWindowInsetsListener onApplyWindowInsetsListener = (View.OnApplyWindowInsetsListener) view.getTag(tg1.tag_window_insets_animation_callback);
        if (onApplyWindowInsetsListener != null) {
            onApplyWindowInsetsListener.onApplyWindowInsets(view, windowInsets);
        }
    }

    public static WindowInsetsCompat b(View view, WindowInsetsCompat windowInsetsCompat, Rect rect) {
        WindowInsets windowInsets = windowInsetsCompat.toWindowInsets();
        if (windowInsets != null) {
            return WindowInsetsCompat.toWindowInsetsCompat(view.computeSystemWindowInsets(windowInsets, rect), view);
        }
        rect.setEmpty();
        return windowInsetsCompat;
    }

    public static void c(View view, OnApplyWindowInsetsListener onApplyWindowInsetsListener) {
        jb2 jb2Var = onApplyWindowInsetsListener != null ? new jb2(view, onApplyWindowInsetsListener) : null;
        if (Build.VERSION.SDK_INT < 30) {
            view.setTag(tg1.tag_on_apply_window_listener, jb2Var);
        }
        if (view.getTag(tg1.tag_compat_insets_dispatch) != null) {
            return;
        }
        if (jb2Var != null) {
            view.setOnApplyWindowInsetsListener(jb2Var);
        } else {
            view.setOnApplyWindowInsetsListener((View.OnApplyWindowInsetsListener) view.getTag(tg1.tag_window_insets_animation_callback));
        }
    }
}
