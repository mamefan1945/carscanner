package defpackage;

import android.content.Context;
import android.view.WindowMetrics;
import androidx.window.embedding.SplitPairRule;
import androidx.window.embedding.SplitPinRule;
import androidx.window.embedding.SplitPlaceholderRule;
import androidx.window.embedding.SplitRule;
import androidx.window.reflection.Predicate2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class k30 implements Predicate2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Context b;
    public final /* synthetic */ SplitRule c;

    public /* synthetic */ k30(SplitRule splitRule, Context context, byte b) {
        this.a = b;
        this.c = splitRule;
        this.b = context;
    }

    @Override // androidx.window.reflection.Predicate2
    public final boolean test(Object obj) {
        switch (this.a) {
            case 0:
                SplitPinRule splitPinRule = (SplitPinRule) this.c;
                Context context = this.b;
                WindowMetrics windowMetrics = (WindowMetrics) obj;
                windowMetrics.getClass();
                return splitPinRule.a(context, windowMetrics);
            case 1:
                SplitPlaceholderRule splitPlaceholderRule = (SplitPlaceholderRule) this.c;
                Context context2 = this.b;
                WindowMetrics windowMetrics2 = (WindowMetrics) obj;
                windowMetrics2.getClass();
                return splitPlaceholderRule.a(context2, windowMetrics2);
            default:
                SplitPairRule splitPairRule = (SplitPairRule) this.c;
                Context context3 = this.b;
                WindowMetrics windowMetrics3 = (WindowMetrics) obj;
                windowMetrics3.getClass();
                return splitPairRule.a(context3, windowMetrics3);
        }
    }
}
