package androidx.window.embedding;

import defpackage.im0;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitPairRule extends SplitRule {
    public final Set h;
    public final SplitRule.FinishBehavior i;
    public final SplitRule.FinishBehavior j;
    public final boolean k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public SplitPairRule(Set set, SplitAttributes splitAttributes, String str, SplitRule.FinishBehavior finishBehavior, SplitRule.FinishBehavior finishBehavior2, boolean z, int i, int i2, int i3, EmbeddingAspectRatio embeddingAspectRatio, EmbeddingAspectRatio embeddingAspectRatio2) {
        super(str, i, i2, i3, embeddingAspectRatio, embeddingAspectRatio2, splitAttributes);
        set.getClass();
        splitAttributes.getClass();
        finishBehavior.getClass();
        finishBehavior2.getClass();
        embeddingAspectRatio.getClass();
        embeddingAspectRatio2.getClass();
        this.h = set;
        this.i = finishBehavior;
        this.j = finishBehavior2;
        this.k = z;
    }

    @Override // androidx.window.embedding.SplitRule, androidx.window.embedding.EmbeddingRule
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof SplitPairRule) || !super.equals(obj)) {
            return false;
        }
        SplitPairRule splitPairRule = (SplitPairRule) obj;
        return im0.c(this.h, splitPairRule.h) && im0.c(this.i, splitPairRule.i) && im0.c(this.j, splitPairRule.j) && this.k == splitPairRule.k;
    }

    public final boolean getClearTop() {
        return this.k;
    }

    public final Set<SplitPairFilter> getFilters() {
        return this.h;
    }

    public final SplitRule.FinishBehavior getFinishPrimaryWithSecondary() {
        return this.i;
    }

    public final SplitRule.FinishBehavior getFinishSecondaryWithPrimary() {
        return this.j;
    }

    @Override // androidx.window.embedding.SplitRule, androidx.window.embedding.EmbeddingRule
    public final int hashCode() {
        return ((this.j.hashCode() + ((this.i.hashCode() + ((this.h.hashCode() + (super.hashCode() * 31)) * 31)) * 31)) * 31) + (this.k ? 1231 : 1237);
    }

    @Override // androidx.window.embedding.SplitRule
    public final String toString() {
        return "SplitPairRule{tag=" + getTag() + ", defaultSplitAttributes=" + getDefaultSplitAttributes() + ", minWidthDp=" + getMinWidthDp() + ", minHeightDp=" + getMinHeightDp() + ", minSmallestWidthDp=" + getMinSmallestWidthDp() + ", maxAspectRatioInPortrait=" + getMaxAspectRatioInPortrait() + ", maxAspectRatioInLandscape=" + getMaxAspectRatioInLandscape() + ", clearTop=" + this.k + ", finishPrimaryWithSecondary=" + this.i + ", finishSecondaryWithPrimary=" + this.j + ", filters=" + this.h + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final Set a;
        public String b;
        public int c;
        public int d;
        public int e;
        public EmbeddingAspectRatio f;
        public EmbeddingAspectRatio g;
        public SplitRule.FinishBehavior h;
        public SplitRule.FinishBehavior i;
        public boolean j;
        public SplitAttributes k;

        /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
        public Builder(SplitPairRule splitPairRule) {
            this(splitPairRule.getFilters());
            splitPairRule.getClass();
            setTag(splitPairRule.getTag()).setMinWidthDp(splitPairRule.getMinWidthDp()).setMinHeightDp(splitPairRule.getMinHeightDp()).setMinSmallestWidthDp(splitPairRule.getMinSmallestWidthDp()).setMaxAspectRatioInPortrait(splitPairRule.getMaxAspectRatioInPortrait()).setMaxAspectRatioInLandscape(splitPairRule.getMaxAspectRatioInLandscape()).setFinishPrimaryWithSecondary(splitPairRule.getFinishPrimaryWithSecondary()).setFinishSecondaryWithPrimary(splitPairRule.getFinishSecondaryWithPrimary()).setClearTop(splitPairRule.getClearTop()).setDefaultSplitAttributes(splitPairRule.getDefaultSplitAttributes());
        }

        public final SplitPairRule build() {
            return new SplitPairRule(this.a, this.k, this.b, this.h, this.i, this.j, this.c, this.d, this.e, this.f, this.g);
        }

        public final Builder setClearTop(boolean z) {
            this.j = z;
            return this;
        }

        public final Builder setDefaultSplitAttributes(SplitAttributes splitAttributes) {
            splitAttributes.getClass();
            this.k = splitAttributes;
            return this;
        }

        public final Builder setFinishPrimaryWithSecondary(SplitRule.FinishBehavior finishBehavior) {
            finishBehavior.getClass();
            this.h = finishBehavior;
            return this;
        }

        public final Builder setFinishSecondaryWithPrimary(SplitRule.FinishBehavior finishBehavior) {
            finishBehavior.getClass();
            this.i = finishBehavior;
            return this;
        }

        public final Builder setMaxAspectRatioInLandscape(EmbeddingAspectRatio embeddingAspectRatio) {
            embeddingAspectRatio.getClass();
            this.g = embeddingAspectRatio;
            return this;
        }

        public final Builder setMaxAspectRatioInPortrait(EmbeddingAspectRatio embeddingAspectRatio) {
            embeddingAspectRatio.getClass();
            this.f = embeddingAspectRatio;
            return this;
        }

        public final Builder setMinHeightDp(int i) {
            this.d = i;
            return this;
        }

        public final Builder setMinSmallestWidthDp(int i) {
            this.e = i;
            return this;
        }

        public final Builder setMinWidthDp(int i) {
            this.c = i;
            return this;
        }

        public final Builder setTag(String str) {
            this.b = str;
            return this;
        }

        public Builder(Set<SplitPairFilter> set) {
            set.getClass();
            this.a = set;
            this.c = 600;
            this.d = 600;
            this.e = 600;
            this.f = SplitRule.SPLIT_MAX_ASPECT_RATIO_PORTRAIT_DEFAULT;
            this.g = SplitRule.SPLIT_MAX_ASPECT_RATIO_LANDSCAPE_DEFAULT;
            this.h = SplitRule.FinishBehavior.NEVER;
            this.i = SplitRule.FinishBehavior.ALWAYS;
            this.k = new SplitAttributes.Builder().build();
        }
    }
}
