package androidx.window.embedding;

import android.app.Activity;
import android.content.ComponentName;
import android.content.Intent;
import defpackage.aw0;
import defpackage.im0;
import defpackage.q2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ActivityFilter {
    public final q2 a;
    public final String b;

    public ActivityFilter(q2 q2Var, String str) {
        q2Var.getClass();
        this.a = q2Var;
        this.b = str;
        aw0 aw0Var = aw0.INSTANCE;
        String str2 = q2Var.a;
        String str3 = q2Var.b;
        aw0Var.getClass();
        aw0.d(str2, str3);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof ActivityFilter)) {
            return false;
        }
        ActivityFilter activityFilter = (ActivityFilter) obj;
        return im0.c(this.a, activityFilter.a) && im0.c(this.b, activityFilter.b);
    }

    public final ComponentName getComponentName() {
        q2 q2Var = this.a;
        return new ComponentName(q2Var.a, q2Var.b);
    }

    public final String getIntentAction() {
        return this.b;
    }

    public final int hashCode() {
        int iHashCode = this.a.hashCode() * 31;
        String str = this.b;
        return iHashCode + (str != null ? str.hashCode() : 0);
    }

    public final boolean matchesActivity(Activity activity) {
        activity.getClass();
        aw0.INSTANCE.getClass();
        if (!aw0.b(activity, this.a)) {
            return false;
        }
        String str = this.b;
        if (str == null) {
            return true;
        }
        Intent intent = activity.getIntent();
        return str.equals(intent != null ? intent.getAction() : null);
    }

    public final boolean matchesIntent(Intent intent) {
        intent.getClass();
        aw0.INSTANCE.getClass();
        if (!aw0.c(intent, this.a)) {
            return false;
        }
        String str = this.b;
        return str == null || str.equals(intent.getAction());
    }

    public final String toString() {
        return "ActivityFilter(componentName=" + this.a + ", intentAction=" + this.b + ')';
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ActivityFilter(ComponentName componentName, String str) {
        this(new q2(componentName), str);
        componentName.getClass();
    }
}
