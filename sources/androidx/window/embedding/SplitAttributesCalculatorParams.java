package androidx.window.embedding;

import android.content.res.Configuration;
import androidx.window.layout.WindowLayoutInfo;
import androidx.window.layout.WindowMetrics;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitAttributesCalculatorParams {
    public final WindowMetrics a;
    public final Configuration b;
    public final WindowLayoutInfo c;
    public final SplitAttributes d;
    public final boolean e;
    public final String f;

    public SplitAttributesCalculatorParams(WindowMetrics windowMetrics, Configuration configuration, WindowLayoutInfo windowLayoutInfo, SplitAttributes splitAttributes, boolean z, String str) {
        windowMetrics.getClass();
        configuration.getClass();
        windowLayoutInfo.getClass();
        splitAttributes.getClass();
        this.a = windowMetrics;
        this.b = configuration;
        this.c = windowLayoutInfo;
        this.d = splitAttributes;
        this.e = z;
        this.f = str;
    }

    public final boolean areDefaultConstraintsSatisfied() {
        return this.e;
    }

    public final SplitAttributes getDefaultSplitAttributes() {
        return this.d;
    }

    public final Configuration getParentConfiguration() {
        return this.b;
    }

    public final WindowLayoutInfo getParentWindowLayoutInfo() {
        return this.c;
    }

    public final WindowMetrics getParentWindowMetrics() {
        return this.a;
    }

    public final String getSplitRuleTag() {
        return this.f;
    }

    public final String toString() {
        return "SplitAttributesCalculatorParams:{windowMetrics=" + this.a + ", configuration=" + this.b + ", windowLayoutInfo=" + this.c + ", defaultSplitAttributes=" + this.d + ", areDefaultConstraintsSatisfied=" + this.e + ", tag=" + this.f + '}';
    }
}
