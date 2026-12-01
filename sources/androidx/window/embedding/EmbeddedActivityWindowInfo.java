package androidx.window.embedding;

import android.graphics.Rect;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EmbeddedActivityWindowInfo {
    public final boolean a;
    public final Rect b;
    public final Rect c;

    public EmbeddedActivityWindowInfo(boolean z, Rect rect, Rect rect2) {
        this.a = z;
        this.b = rect;
        this.c = rect2;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof EmbeddedActivityWindowInfo)) {
            return false;
        }
        EmbeddedActivityWindowInfo embeddedActivityWindowInfo = (EmbeddedActivityWindowInfo) obj;
        return this.a == embeddedActivityWindowInfo.a && this.b.equals(embeddedActivityWindowInfo.b) && this.c.equals(embeddedActivityWindowInfo.c);
    }

    public final Rect getBoundsInParentHost() {
        return this.c;
    }

    public final Rect getParentHostBounds() {
        return this.b;
    }

    public final int hashCode() {
        int i = this.a ? 1231 : 1237;
        return this.c.hashCode() + ((this.b.hashCode() + (i * 31)) * 31);
    }

    public final boolean isEmbedded() {
        return this.a;
    }

    public final String toString() {
        return "EmbeddedActivityWindowInfo{isEmbedded=" + this.a + ", parentHostBounds=" + this.b + ", boundsInParentHost=" + this.c + '}';
    }
}
