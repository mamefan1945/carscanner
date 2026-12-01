package androidx.window.embedding;

import android.app.Activity;
import android.os.IBinder;
import androidx.window.WindowSdkExtensions;
import defpackage.dm0;
import defpackage.im0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitInfo {
    public final ActivityStack a;
    public final ActivityStack b;
    public final SplitAttributes c;
    public final IBinder d;
    public final androidx.window.extensions.embedding.SplitInfo.Token e;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SplitInfo(ActivityStack activityStack, ActivityStack activityStack2, SplitAttributes splitAttributes, IBinder iBinder) {
        this(activityStack, activityStack2, splitAttributes, iBinder, null);
        activityStack.getClass();
        activityStack2.getClass();
        splitAttributes.getClass();
        iBinder.getClass();
        WindowSdkExtensions.Companion.getInstance().b(new dm0(3, 4, 1));
    }

    public final boolean contains(Activity activity) {
        activity.getClass();
        return this.a.contains(activity) || this.b.contains(activity);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof SplitInfo)) {
            return false;
        }
        SplitInfo splitInfo = (SplitInfo) obj;
        return im0.c(this.a, splitInfo.a) && im0.c(this.b, splitInfo.b) && im0.c(this.c, splitInfo.c) && im0.c(this.e, splitInfo.e) && im0.c(this.d, splitInfo.d);
    }

    public final ActivityStack getPrimaryActivityStack() {
        return this.a;
    }

    public final ActivityStack getSecondaryActivityStack() {
        return this.b;
    }

    public final SplitAttributes getSplitAttributes() {
        return this.c;
    }

    public final int hashCode() {
        int iHashCode = (this.c.hashCode() + ((this.b.hashCode() + (this.a.hashCode() * 31)) * 31)) * 31;
        androidx.window.extensions.embedding.SplitInfo.Token token = this.e;
        int iHashCode2 = (iHashCode + (token != null ? token.hashCode() : 0)) * 31;
        IBinder iBinder = this.d;
        return iHashCode2 + (iBinder != null ? iBinder.hashCode() : 0);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("SplitInfo:{");
        sb.append("primaryActivityStack=" + this.a + ", ");
        sb.append("secondaryActivityStack=" + this.b + ", ");
        sb.append("splitAttributes=" + this.c + ", ");
        if (this.e != null) {
            sb.append("token=" + this.e);
        }
        IBinder iBinder = this.d;
        if (iBinder != null) {
            sb.append("binder=" + iBinder);
        }
        sb.append("}");
        return sb.toString();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SplitInfo(ActivityStack activityStack, ActivityStack activityStack2, SplitAttributes splitAttributes, androidx.window.extensions.embedding.SplitInfo.Token token) {
        this(activityStack, activityStack2, splitAttributes, null, token);
        activityStack.getClass();
        activityStack2.getClass();
        splitAttributes.getClass();
        token.getClass();
    }

    private SplitInfo(ActivityStack activityStack, ActivityStack activityStack2, SplitAttributes splitAttributes, IBinder iBinder, androidx.window.extensions.embedding.SplitInfo.Token token) {
        this.a = activityStack;
        this.b = activityStack2;
        this.c = splitAttributes;
        this.d = iBinder;
        this.e = token;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public SplitInfo(ActivityStack activityStack, ActivityStack activityStack2, SplitAttributes splitAttributes) {
        this(activityStack, activityStack2, splitAttributes, null, null);
        activityStack.getClass();
        activityStack2.getClass();
        splitAttributes.getClass();
    }
}
