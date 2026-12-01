package androidx.window.embedding;

import android.content.Context;
import android.graphics.Rect;
import android.os.Build;
import android.view.WindowMetrics;
import defpackage.b2;
import defpackage.dx1;
import defpackage.ex1;
import defpackage.im0;
import defpackage.jj1;
import defpackage.nc1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SplitRule extends EmbeddingRule {
    public static final int SPLIT_MIN_DIMENSION_ALWAYS_ALLOW = 0;
    public static final int SPLIT_MIN_DIMENSION_DP_DEFAULT = 600;
    public final int b;
    public final int c;
    public final int d;
    public final EmbeddingAspectRatio e;
    public final EmbeddingAspectRatio f;
    public final SplitAttributes g;
    public static final Companion Companion = new Companion(0);
    public static final EmbeddingAspectRatio SPLIT_MAX_ASPECT_RATIO_PORTRAIT_DEFAULT = EmbeddingAspectRatio.Companion.ratio(1.4f);
    public static final EmbeddingAspectRatio SPLIT_MAX_ASPECT_RATIO_LANDSCAPE_DEFAULT = EmbeddingAspectRatio.ALWAYS_ALLOW;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public SplitRule(String str, int i, int i2, int i3, EmbeddingAspectRatio embeddingAspectRatio, EmbeddingAspectRatio embeddingAspectRatio2, SplitAttributes splitAttributes) {
        super(str);
        embeddingAspectRatio.getClass();
        embeddingAspectRatio2.getClass();
        splitAttributes.getClass();
        this.b = i;
        this.c = i2;
        this.d = i3;
        this.e = embeddingAspectRatio;
        this.f = embeddingAspectRatio2;
        this.g = splitAttributes;
        nc1.e(i, "minWidthDp must be non-negative");
        nc1.e(i2, "minHeightDp must be non-negative");
        nc1.e(i3, "minSmallestWidthDp must be non-negative");
    }

    /* JADX WARN: Code duplicated, block: B:37:0x0082  */
    /* JADX WARN: Code duplicated, block: B:38:0x0084  */
    public final boolean a(Context context, WindowMetrics windowMetrics) {
        float fA;
        boolean z;
        int i = Build.VERSION.SDK_INT;
        if (i > 30) {
            dx1.INSTANCE.getClass();
            Rect rectA = dx1.a(windowMetrics);
            if (i <= 33) {
                fA = context.getResources().getDisplayMetrics().density;
            } else {
                ex1.INSTANCE.getClass();
                fA = ex1.a(context, windowMetrics);
            }
            int iWidth = rectA.width();
            int iHeight = rectA.height();
            if (iWidth != 0 && iHeight != 0) {
                int i2 = this.b;
                int i3 = (int) ((i2 * fA) + 0.5f);
                int i4 = this.c;
                int i5 = (int) ((i4 * fA) + 0.5f);
                int i6 = this.d;
                int i7 = (int) ((i6 * fA) + 0.5f);
                boolean z2 = i2 == 0 || iWidth >= i3;
                boolean z3 = i4 == 0 || iHeight >= i5;
                boolean z4 = i6 == 0 || Math.min(iWidth, iHeight) >= i7;
                if (iHeight >= iWidth) {
                    EmbeddingAspectRatio embeddingAspectRatio = EmbeddingAspectRatio.ALWAYS_ALLOW;
                    EmbeddingAspectRatio embeddingAspectRatio2 = this.e;
                    if (im0.c(embeddingAspectRatio2, embeddingAspectRatio) || (iHeight * 1.0f) / iWidth <= embeddingAspectRatio2.b) {
                        z = true;
                    } else {
                        z = false;
                    }
                } else {
                    EmbeddingAspectRatio embeddingAspectRatio3 = EmbeddingAspectRatio.ALWAYS_ALLOW;
                    EmbeddingAspectRatio embeddingAspectRatio4 = this.f;
                    if (im0.c(embeddingAspectRatio4, embeddingAspectRatio3) || (iWidth * 1.0f) / iHeight <= embeddingAspectRatio4.b) {
                        z = true;
                    } else {
                        z = false;
                    }
                }
                if (z2 && z3 && z4 && z) {
                    return true;
                }
            }
        }
        return false;
    }

    @Override // androidx.window.embedding.EmbeddingRule
    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof SplitRule) || !super.equals(obj)) {
            return false;
        }
        SplitRule splitRule = (SplitRule) obj;
        return this.b == splitRule.b && this.c == splitRule.c && this.d == splitRule.d && im0.c(this.e, splitRule.e) && im0.c(this.f, splitRule.f) && im0.c(this.g, splitRule.g);
    }

    public final SplitAttributes getDefaultSplitAttributes() {
        return this.g;
    }

    public final EmbeddingAspectRatio getMaxAspectRatioInLandscape() {
        return this.f;
    }

    public final EmbeddingAspectRatio getMaxAspectRatioInPortrait() {
        return this.e;
    }

    public final int getMinHeightDp() {
        return this.c;
    }

    public final int getMinSmallestWidthDp() {
        return this.d;
    }

    public final int getMinWidthDp() {
        return this.b;
    }

    @Override // androidx.window.embedding.EmbeddingRule
    public int hashCode() {
        return this.g.hashCode() + ((this.f.hashCode() + ((this.e.hashCode() + (((((((super.hashCode() * 31) + this.b) * 31) + this.c) * 31) + this.d) * 31)) * 31)) * 31);
    }

    public String toString() {
        return "SplitRule{ tag=" + getTag() + ", defaultSplitAttributes=" + this.g + ", minWidthDp=" + this.b + ", minHeightDp=" + this.c + ", minSmallestWidthDp=" + this.d + ", maxAspectRatioInPortrait=" + this.e + ", maxAspectRatioInLandscape=" + this.f + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FinishBehavior {
        public final String a;
        public final byte b;
        public static final Companion Companion = new Companion(0);
        public static final FinishBehavior NEVER = new FinishBehavior("NEVER", 0);
        public static final FinishBehavior ALWAYS = new FinishBehavior("ALWAYS", 1);
        public static final FinishBehavior ADJACENT = new FinishBehavior("ADJACENT", 2);

        /* JADX WARN: Multi-variable type inference failed */
        public FinishBehavior(String str, int i) {
            this.a = str;
            this.b = i;
        }

        public final String toString() {
            return this.a;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            public static FinishBehavior a(int i) {
                FinishBehavior finishBehavior = FinishBehavior.NEVER;
                if (i == finishBehavior.b) {
                    return finishBehavior;
                }
                FinishBehavior finishBehavior2 = FinishBehavior.ALWAYS;
                if (i == finishBehavior2.b) {
                    return finishBehavior2;
                }
                FinishBehavior finishBehavior3 = FinishBehavior.ADJACENT;
                if (i == finishBehavior3.b) {
                    return finishBehavior3;
                }
                jj1.h(b2.j(i, "Unknown finish behavior:"));
                return null;
            }

            private Companion() {
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }
}
