package defpackage;

import android.content.Context;
import android.util.Log;
import androidx.window.WindowSdkExtensions;
import androidx.window.embedding.EmbeddingBackend;
import androidx.window.embedding.d;
import androidx.window.embedding.k;
import androidx.window.embedding.o;
import androidx.window.extensions.embedding.ActivityEmbeddingComponent;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x70 {
    public static k a(Context context) {
        ClassLoader classLoader;
        int extensionVersion = WindowSdkExtensions.Companion.getInstance().getExtensionVersion();
        k kVar = null;
        if (extensionVersion >= 1) {
            try {
                k.Companion.getClass();
                if (z30.c() && (classLoader = EmbeddingBackend.class.getClassLoader()) != null) {
                    ActivityEmbeddingComponent activityEmbeddingComponentA = z30.a();
                    d dVar = new d(new hs(classLoader));
                    kVar = new k(activityEmbeddingComponentA, dVar, new hs(classLoader), context, extensionVersion >= 8 ? new o(activityEmbeddingComponentA, dVar) : null, extensionVersion >= 6 ? new u3(activityEmbeddingComponentA) : null);
                }
            } catch (Throwable th) {
                Log.d("EmbeddingBackend", "Failed to load embedding extension: " + th);
            }
        }
        if (kVar == null) {
            Log.d("EmbeddingBackend", "No supported embedding extension found");
        }
        return kVar;
    }
}
