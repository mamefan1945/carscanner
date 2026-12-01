package defpackage;

import android.util.Log;
import androidx.window.embedding.k;
import androidx.window.extensions.WindowExtensions;
import androidx.window.extensions.WindowExtensionsProvider;
import androidx.window.extensions.embedding.ActivityEmbeddingComponent;
import java.lang.reflect.Proxy;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z30 {
    public static ActivityEmbeddingComponent a() {
        if (!c()) {
            return b();
        }
        ClassLoader classLoader = k.class.getClassLoader();
        if (classLoader != null) {
            hs hsVar = new hs(classLoader);
            WindowExtensions windowExtensions = WindowExtensionsProvider.getWindowExtensions();
            windowExtensions.getClass();
            ActivityEmbeddingComponent activityEmbeddingComponentA = new qp1(classLoader, hsVar, windowExtensions).a();
            if (activityEmbeddingComponentA != null) {
                return activityEmbeddingComponentA;
            }
        }
        return b();
    }

    public static ActivityEmbeddingComponent b() {
        Object objNewProxyInstance = Proxy.newProxyInstance(k.class.getClassLoader(), new Class[]{ActivityEmbeddingComponent.class}, new y30());
        objNewProxyInstance.getClass();
        return (ActivityEmbeddingComponent) objNewProxyInstance;
    }

    public static boolean c() {
        try {
            ClassLoader classLoader = k.class.getClassLoader();
            if (classLoader == null) {
                return false;
            }
            hs hsVar = new hs(classLoader);
            WindowExtensions windowExtensions = WindowExtensionsProvider.getWindowExtensions();
            windowExtensions.getClass();
            return new qp1(classLoader, hsVar, windowExtensions).a() != null;
        } catch (NoClassDefFoundError unused) {
            Log.d("EmbeddingCompat", "Embedding extension version not found");
            return false;
        } catch (UnsupportedOperationException unused2) {
            Log.d("EmbeddingCompat", "Stub Extension");
            return false;
        }
    }
}
