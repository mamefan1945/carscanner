package androidx.window.embedding;

import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j extends EmbeddingBounds.Dimension {
    public final float b;

    public j(float f) {
        super("dimension in ratio:" + f);
        this.b = f;
        double d = (double) f;
        if (d <= 0.0d || d > 1.0d) {
            jj1.h("Ratio must be in range (0.0, 1.0]");
            throw null;
        }
    }
}
