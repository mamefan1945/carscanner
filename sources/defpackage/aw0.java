package defpackage;

import android.app.Activity;
import android.content.ComponentName;
import android.content.Intent;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class aw0 {
    public static final aw0 INSTANCE = new aw0();
    public static final boolean sDebugMatchers = false;
    public static final String sMatchersTag = "SplitRuleResolution";

    /* JADX WARN: Code duplicated, block: B:27:0x004d A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:28:0x004e A[RETURN] */
    public static boolean a(q2 q2Var, q2 q2Var2) {
        q2Var2.getClass();
        String str = q2Var2.b;
        String str2 = q2Var2.a;
        if (q2Var == null) {
            if (str2.equals("*") && str.equals("*")) {
                return true;
            }
            return false;
        }
        String str3 = q2Var.b;
        String str4 = q2Var.a;
        if (ty1.v(0, 2, q2Var.toString(), "*", false) >= 0) {
            jj1.h("Wildcard can only be part of the rule.");
            return false;
        }
        boolean z = str4.equals(str2) || e(str4, str2);
        boolean z2 = str3.equals(str) || e(str3, str);
        if (z && z2) {
            return true;
        }
        return false;
    }

    public static boolean b(Activity activity, q2 q2Var) {
        q2Var.getClass();
        ComponentName componentName = activity.getComponentName();
        componentName.getClass();
        if (a(new q2(componentName), q2Var)) {
            return true;
        }
        Intent intent = activity.getIntent();
        if (intent == null) {
            return false;
        }
        INSTANCE.getClass();
        return c(intent, q2Var);
    }

    public static boolean c(Intent intent, q2 q2Var) {
        String str;
        q2Var.getClass();
        String str2 = q2Var.a;
        ComponentName component = intent.getComponent();
        if (a(component != null ? new q2(component) : null, q2Var)) {
            return true;
        }
        if (intent.getComponent() == null && (str = intent.getPackage()) != null) {
            return (str.equals(str2) || e(str, str2)) && q2Var.b.equals("*");
        }
        return false;
    }

    public static void d(String str, String str2) {
        if (str.length() <= 0) {
            jj1.h("Package name must not be empty");
            return;
        }
        if (str2.length() <= 0) {
            jj1.h("Activity class name must not be empty");
            return;
        }
        if (ty1.v(0, 2, str, "*", false) >= 0 && ty1.v(0, 6, str, "*", false) != str.length() - 1) {
            jj1.h("Wildcard in package name is only allowed at the end.");
        } else {
            if (ty1.v(0, 2, str2, "*", false) < 0 || ty1.v(0, 6, str2, "*", false) == str2.length() - 1) {
                return;
            }
            jj1.h("Wildcard in class name is only allowed at the end.");
        }
    }

    public static boolean e(String str, String str2) {
        if (ty1.v(0, 2, str2, "*", false) >= 0) {
            if (str2.equals("*")) {
                return true;
            }
            if (ty1.v(0, 6, str2, "*", false) == str2.lastIndexOf("*", str2.length() - 1) && str2.endsWith("*")) {
                return str.startsWith(str2.substring(0, str2.length() - 1));
            }
            jj1.h("Name pattern with a wildcard must only contain a single wildcard in the end");
        }
        return false;
    }
}
