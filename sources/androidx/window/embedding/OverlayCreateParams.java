package androidx.window.embedding;

import defpackage.dm0;
import defpackage.pj1;
import defpackage.qw;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OverlayCreateParams {
    public static final Companion Companion = new Companion(0);
    public final String a;
    public final OverlayAttributes b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public String a;
        public OverlayAttributes b;

        public final OverlayCreateParams build() {
            String strGenerateOverlayTag = this.a;
            if (strGenerateOverlayTag == null) {
                strGenerateOverlayTag = OverlayCreateParams.Companion.generateOverlayTag();
            }
            OverlayAttributes overlayAttributesBuild = this.b;
            if (overlayAttributesBuild == null) {
                overlayAttributesBuild = new OverlayAttributes.Builder().build();
            }
            return new OverlayCreateParams(strGenerateOverlayTag, overlayAttributesBuild);
        }

        public final Builder setOverlayAttributes(OverlayAttributes overlayAttributes) {
            overlayAttributes.getClass();
            this.b = overlayAttributes;
            return this;
        }

        public final Builder setTag(String str) {
            str.getClass();
            this.a = str;
            return this;
        }
    }

    public /* synthetic */ OverlayCreateParams(String str, OverlayAttributes overlayAttributes, int i, qw qwVar) {
        this((i & 1) != 0 ? Companion.generateOverlayTag() : str, (i & 2) != 0 ? new OverlayAttributes.Builder().build() : overlayAttributes);
    }

    public static final String generateOverlayTag() {
        return Companion.generateOverlayTag();
    }

    public final OverlayAttributes getOverlayAttributes() {
        return this.b;
    }

    public final String getTag() {
        return this.a;
    }

    public final String toString() {
        return pj1.a(OverlayCreateParams.class).getSimpleName() + ":{ , tag=" + this.a + ", attrs=" + this.b + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final String generateOverlayTag() {
            String string = UUID.randomUUID().toString();
            string.getClass();
            return string.substring(0, new dm0(0, 32, 1).b + 1);
        }

        private Companion() {
        }
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public OverlayCreateParams(String str) {
        this(str, null, 2, 0 == true ? 1 : 0);
        str.getClass();
    }

    public OverlayCreateParams(String str, OverlayAttributes overlayAttributes) {
        str.getClass();
        overlayAttributes.getClass();
        this.a = str;
        this.b = overlayAttributes;
    }

    public OverlayCreateParams() {
        this(null, 0 == true ? 1 : 0, 3, 0 == true ? 1 : 0);
    }
}
