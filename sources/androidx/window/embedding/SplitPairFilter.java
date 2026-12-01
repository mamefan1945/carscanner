package androidx.window.embedding;

import android.app.Activity;
import android.content.ComponentName;
import android.content.Intent;
import defpackage.aw0;
import defpackage.im0;
import defpackage.q2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitPairFilter {
    public final q2 a;
    public final q2 b;
    public final String c;

    public SplitPairFilter(q2 q2Var, q2 q2Var2, String str) {
        q2Var.getClass();
        q2Var2.getClass();
        this.a = q2Var;
        this.b = q2Var2;
        this.c = str;
        aw0 aw0Var = aw0.INSTANCE;
        String str2 = q2Var.a;
        String str3 = q2Var.b;
        aw0Var.getClass();
        aw0.d(str2, str3);
        aw0.d(q2Var2.a, q2Var2.b);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!SplitPairFilter.class.equals(obj != null ? obj.getClass() : null)) {
            return false;
        }
        obj.getClass();
        SplitPairFilter splitPairFilter = (SplitPairFilter) obj;
        return im0.c(this.a, splitPairFilter.a) && im0.c(this.b, splitPairFilter.b) && im0.c(this.c, splitPairFilter.c);
    }

    public final ComponentName getPrimaryActivityName() {
        q2 q2Var = this.a;
        return new ComponentName(q2Var.a, q2Var.b);
    }

    public final String getSecondaryActivityIntentAction() {
        return this.c;
    }

    public final ComponentName getSecondaryActivityName() {
        q2 q2Var = this.b;
        return new ComponentName(q2Var.a, q2Var.b);
    }

    public final int hashCode() {
        int iHashCode = (this.b.hashCode() + (this.a.hashCode() * 31)) * 31;
        String str = this.c;
        return iHashCode + (str != null ? str.hashCode() : 0);
    }

    public final boolean matchesActivityIntentPair(Activity activity, Intent intent) {
        activity.getClass();
        intent.getClass();
        aw0.INSTANCE.getClass();
        if (!aw0.b(activity, this.a) || !aw0.c(intent, this.b)) {
            return false;
        }
        String str = this.c;
        return str == null || str.equals(intent.getAction());
    }

    public final boolean matchesActivityPair(Activity activity, Activity activity2) {
        activity.getClass();
        activity2.getClass();
        aw0.INSTANCE.getClass();
        if (!aw0.b(activity, this.a) || !aw0.b(activity2, this.b)) {
            return false;
        }
        String str = this.c;
        if (str == null) {
            return true;
        }
        Intent intent = activity2.getIntent();
        return str.equals(intent != null ? intent.getAction() : null);
    }

    public final String toString() {
        return "SplitPairFilter{primaryActivityName=" + getPrimaryActivityName() + ", secondaryActivityName=" + getSecondaryActivityName() + ", secondaryActivityAction=" + this.c + '}';
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SplitPairFilter(ComponentName componentName, ComponentName componentName2, String str) {
        this(new q2(componentName), new q2(componentName2), str);
        componentName.getClass();
        componentName2.getClass();
    }
}
