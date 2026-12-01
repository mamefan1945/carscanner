package androidx.window.embedding;

import android.app.Activity;
import defpackage.im0;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ActivityStack {
    public final List a;
    public final boolean b;
    public final androidx.window.extensions.embedding.ActivityStack.Token c;

    public ActivityStack(List<? extends Activity> list, boolean z, androidx.window.extensions.embedding.ActivityStack.Token token) {
        list.getClass();
        this.a = list;
        this.b = z;
        this.c = token;
    }

    public final boolean contains(Activity activity) {
        activity.getClass();
        return this.a.contains(activity);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof ActivityStack)) {
            return false;
        }
        ActivityStack activityStack = (ActivityStack) obj;
        return im0.c(this.a, activityStack.a) && this.b == activityStack.b && im0.c(this.c, activityStack.c);
    }

    public final int hashCode() {
        int iHashCode = ((this.a.hashCode() * 31) + (this.b ? 1231 : 1237)) * 31;
        androidx.window.extensions.embedding.ActivityStack.Token token = this.c;
        return iHashCode + (token != null ? token.hashCode() : 0);
    }

    public final boolean isEmpty() {
        return this.b;
    }

    public final String toString() {
        return "ActivityStack{activitiesInProcess=" + this.a + ", isEmpty=" + this.b + ", token=" + this.c + '}';
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ActivityStack(List<? extends Activity> list, boolean z) {
        this(list, z, null);
        list.getClass();
    }
}
