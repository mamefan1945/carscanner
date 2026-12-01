package defpackage;

import android.graphics.Rect;
import android.util.Log;
import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.j;
import androidx.core.view.n;
import java.lang.reflect.Constructor;
import java.lang.reflect.Field;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hf2 extends j {
    public static Field h = null;
    public static boolean i = false;
    public static Constructor j = null;
    public static boolean k = false;
    public WindowInsets f;
    public Insets g;

    public hf2() {
        this.f = r();
    }

    private static WindowInsets r() {
        if (!i) {
            try {
                h = WindowInsets.class.getDeclaredField("CONSUMED");
            } catch (ReflectiveOperationException e) {
                Log.i("WindowInsetsCompat", "Could not retrieve WindowInsets.CONSUMED field", e);
            }
            i = true;
        }
        Field field = h;
        if (field != null) {
            try {
                WindowInsets windowInsets = (WindowInsets) field.get(null);
                if (windowInsets != null) {
                    return new WindowInsets(windowInsets);
                }
            } catch (ReflectiveOperationException e2) {
                Log.i("WindowInsetsCompat", "Could not get value from WindowInsets.CONSUMED field", e2);
            }
        }
        if (!k) {
            try {
                j = WindowInsets.class.getConstructor(Rect.class);
            } catch (ReflectiveOperationException e3) {
                Log.i("WindowInsetsCompat", "Could not retrieve WindowInsets(Rect) constructor", e3);
            }
            k = true;
        }
        Constructor constructor = j;
        if (constructor != null) {
            try {
                return (WindowInsets) constructor.newInstance(new Rect());
            } catch (ReflectiveOperationException e4) {
                Log.i("WindowInsetsCompat", "Could not invoke WindowInsets(Rect) constructor", e4);
            }
        }
        return null;
    }

    @Override // androidx.core.view.j
    public WindowInsetsCompat b() {
        a();
        WindowInsetsCompat windowInsetsCompat = WindowInsetsCompat.toWindowInsetsCompat(this.f);
        windowInsetsCompat.a.z(this.b);
        Insets insets = this.g;
        n nVar = windowInsetsCompat.a;
        nVar.C(insets);
        nVar.y(this.c);
        nVar.E(this.d);
        nVar.F(this.e);
        return windowInsetsCompat;
    }

    @Override // androidx.core.view.j
    public void m(Insets insets) {
        this.g = insets;
    }

    @Override // androidx.core.view.j
    public void o(Insets insets) {
        WindowInsets windowInsets = this.f;
        if (windowInsets != null) {
            this.f = windowInsets.replaceSystemWindowInsets(insets.left, insets.top, insets.right, insets.bottom);
        }
    }

    public hf2(WindowInsetsCompat windowInsetsCompat) {
        super(windowInsetsCompat);
        this.f = windowInsetsCompat.toWindowInsets();
    }
}
