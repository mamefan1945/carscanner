package defpackage;

import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.res.TypedArray;
import android.net.Uri;
import android.util.AttributeSet;
import androidx.navigation.NavDestination;
import androidx.navigation.NavInflater;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x2 extends NavDestination {
    public Intent g;
    public String h;

    public static String d(Context context, String str) {
        if (str == null) {
            return null;
        }
        String packageName = context.getPackageName();
        packageName.getClass();
        return bz1.s(str, NavInflater.APPLICATION_ID_PLACEHOLDER, packageName);
    }

    @Override // androidx.navigation.NavDestination
    public final boolean equals(Object obj) {
        boolean zFilterEquals;
        if (this == obj) {
            return true;
        }
        if (obj != null && (obj instanceof x2) && super.equals(obj)) {
            Intent intent = this.g;
            if (intent != null) {
                zFilterEquals = intent.filterEquals(((x2) obj).g);
            } else {
                zFilterEquals = ((x2) obj).g == null;
            }
            if (zFilterEquals && im0.c(this.h, ((x2) obj).h)) {
                return true;
            }
        }
        return false;
    }

    @Override // androidx.navigation.NavDestination
    public final int hashCode() {
        int iHashCode = super.hashCode() * 31;
        Intent intent = this.g;
        int iFilterHashCode = (iHashCode + (intent != null ? intent.filterHashCode() : 0)) * 31;
        String str = this.h;
        return iFilterHashCode + (str != null ? str.hashCode() : 0);
    }

    @Override // androidx.navigation.NavDestination
    public final void onInflate(Context context, AttributeSet attributeSet) {
        context.getClass();
        attributeSet.getClass();
        super.onInflate(context, attributeSet);
        TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, li1.ActivityNavigator);
        typedArrayObtainAttributes.getClass();
        String strD = d(context, typedArrayObtainAttributes.getString(li1.ActivityNavigator_targetPackage));
        Intent intent = this.g;
        if (intent == null) {
            intent = new Intent();
            this.g = intent;
        }
        intent.setPackage(strD);
        String string = typedArrayObtainAttributes.getString(li1.ActivityNavigator_android_name);
        if (string != null) {
            if (string.charAt(0) == '.') {
                string = context.getPackageName() + string;
            }
            ComponentName componentName = new ComponentName(context, string);
            Intent intent2 = this.g;
            if (intent2 == null) {
                intent2 = new Intent();
                this.g = intent2;
            }
            intent2.setComponent(componentName);
        }
        String string2 = typedArrayObtainAttributes.getString(li1.ActivityNavigator_action);
        Intent intent3 = this.g;
        if (intent3 == null) {
            intent3 = new Intent();
            this.g = intent3;
        }
        intent3.setAction(string2);
        String strD2 = d(context, typedArrayObtainAttributes.getString(li1.ActivityNavigator_data));
        if (strD2 != null) {
            Uri uri = Uri.parse(strD2);
            Intent intent4 = this.g;
            if (intent4 == null) {
                intent4 = new Intent();
                this.g = intent4;
            }
            intent4.setData(uri);
        }
        this.h = d(context, typedArrayObtainAttributes.getString(li1.ActivityNavigator_dataPattern));
        typedArrayObtainAttributes.recycle();
    }

    @Override // androidx.navigation.NavDestination
    public final boolean supportsActions() {
        return false;
    }

    @Override // androidx.navigation.NavDestination
    public final String toString() {
        Intent intent = this.g;
        ComponentName component = intent != null ? intent.getComponent() : null;
        StringBuilder sb = new StringBuilder(super.toString());
        if (component != null) {
            sb.append(" class=");
            sb.append(component.getClassName());
        } else {
            Intent intent2 = this.g;
            String action = intent2 != null ? intent2.getAction() : null;
            if (action != null) {
                sb.append(" action=");
                sb.append(action);
            }
        }
        return sb.toString();
    }
}
