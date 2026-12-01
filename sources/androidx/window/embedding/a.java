package androidx.window.embedding;

import android.os.Bundle;
import defpackage.im0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a {
    public static final a INSTANCE = new a();

    public static void a(Bundle bundle, String str, EmbeddingBounds.Dimension dimension) {
        Bundle bundle2 = new Bundle();
        if (im0.c(dimension, EmbeddingBounds.Dimension.DIMENSION_EXPANDED)) {
            bundle2.putString("androidx.window.embedding.EmbeddingBounds.dimension_type", "expanded");
        } else if (im0.c(dimension, EmbeddingBounds.Dimension.DIMENSION_HINGE)) {
            bundle2.putString("androidx.window.embedding.EmbeddingBounds.dimension_type", "hinge");
        } else if (dimension instanceof j) {
            bundle2.putString("androidx.window.embedding.EmbeddingBounds.dimension_type", "ratio");
            bundle2.putFloat("androidx.window.embedding.EmbeddingBounds.dimension_value", ((j) dimension).b);
        } else if (dimension instanceof i) {
            bundle2.putString("androidx.window.embedding.EmbeddingBounds.dimension_type", "pixel");
            bundle2.putInt("androidx.window.embedding.EmbeddingBounds.dimension_value", ((i) dimension).b);
        }
        bundle.putBundle(str, bundle2);
    }

    public static void b(Bundle bundle, androidx.window.extensions.embedding.ActivityStack.Token token) {
        bundle.putBundle("androidx.window.extensions.embedding.ActivityStackToken", token.toBundle());
    }
}
