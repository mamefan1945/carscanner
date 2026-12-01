package androidx.window.embedding;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitPinRule extends SplitRule {
    public final boolean h;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public String a;
        public int b = 600;
        public int c = 600;
        public int d = 600;
        public EmbeddingAspectRatio e = SplitRule.SPLIT_MAX_ASPECT_RATIO_PORTRAIT_DEFAULT;
        public EmbeddingAspectRatio f = SplitRule.SPLIT_MAX_ASPECT_RATIO_LANDSCAPE_DEFAULT;
        public SplitAttributes g = new SplitAttributes.Builder().build();
        public boolean h;

        public final SplitPinRule build() {
            return new SplitPinRule(this.a, this.g, this.h, this.b, this.c, this.d, this.e, this.f);
        }

        public final Builder setDefaultSplitAttributes(SplitAttributes splitAttributes) {
            splitAttributes.getClass();
            this.g = splitAttributes;
            return this;
        }

        public final Builder setMaxAspectRatioInLandscape(EmbeddingAspectRatio embeddingAspectRatio) {
            embeddingAspectRatio.getClass();
            this.f = embeddingAspectRatio;
            return this;
        }

        public final Builder setMaxAspectRatioInPortrait(EmbeddingAspectRatio embeddingAspectRatio) {
            embeddingAspectRatio.getClass();
            this.e = embeddingAspectRatio;
            return this;
        }

        public final Builder setMinHeightDp(int i) {
            this.c = i;
            return this;
        }

        public final Builder setMinSmallestWidthDp(int i) {
            this.d = i;
            return this;
        }

        public final Builder setMinWidthDp(int i) {
            this.b = i;
            return this;
        }

        public final Builder setSticky(boolean z) {
            this.h = z;
            return this;
        }

        public final Builder setTag(String str) {
            this.a = str;
            return this;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public SplitPinRule(String str, SplitAttributes splitAttributes, boolean z, int i, int i2, int i3, EmbeddingAspectRatio embeddingAspectRatio, EmbeddingAspectRatio embeddingAspectRatio2) {
        super(str, i, i2, i3, embeddingAspectRatio, embeddingAspectRatio2, splitAttributes);
        splitAttributes.getClass();
        embeddingAspectRatio.getClass();
        embeddingAspectRatio2.getClass();
        this.h = z;
    }

    @Override // androidx.window.embedding.SplitRule, androidx.window.embedding.EmbeddingRule
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if ((obj instanceof SplitPinRule) && super.equals(obj)) {
            return this.h == ((SplitPinRule) obj).h;
        }
        return false;
    }

    @Override // androidx.window.embedding.SplitRule, androidx.window.embedding.EmbeddingRule
    public final int hashCode() {
        return (super.hashCode() * 31) + (this.h ? 1231 : 1237);
    }

    public final boolean isSticky() {
        return this.h;
    }

    @Override // androidx.window.embedding.SplitRule
    public final String toString() {
        return "SplitPinRule{tag=" + getTag() + ", defaultSplitAttributes=" + getDefaultSplitAttributes() + ", isSticky=" + this.h + '}';
    }
}
