package defpackage;

import android.util.Log;
import androidx.window.extensions.WindowExtensionsProvider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l80 {
    public static final l80 INSTANCE = new l80();
    public static final String a = pj1.a(l80.class).getSimpleName();

    public static int a() {
        String str = a;
        try {
            return WindowExtensionsProvider.getWindowExtensions().getVendorApiLevel();
        } catch (NoClassDefFoundError unused) {
            nh.INSTANCE.getClass();
            if (nh.a != pa2.LOG) {
                return 0;
            }
            Log.d(str, "Embedding extension version not found");
            return 0;
        } catch (UnsupportedOperationException unused2) {
            nh.INSTANCE.getClass();
            if (nh.a != pa2.LOG) {
                return 0;
            }
            Log.d(str, "Stub Extension");
            return 0;
        }
    }
}
