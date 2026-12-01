package androidx.navigation;

import android.app.Activity;
import android.app.PendingIntent;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.os.Parcelable;
import androidx.core.app.TaskStackBuilder;
import androidx.navigation.internal.NavContext;
import defpackage.a12;
import defpackage.b2;
import defpackage.cb;
import defpackage.j90;
import defpackage.my1;
import defpackage.p31;
import defpackage.px2;
import defpackage.q31;
import defpackage.ts1;
import defpackage.u31;
import defpackage.uo;
import defpackage.v2;
import defpackage.vs1;
import defpackage.zx;
import java.util.ArrayList;
import java.util.Iterator;
import kotlin.sequences.Sequence;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavDeepLinkBuilder {
    public final Context a;
    public final NavContext b;
    public final Intent c;
    public NavGraph d;
    public final ArrayList e;
    public Bundle f;

    public NavDeepLinkBuilder(Context context) {
        Intent launchIntentForPackage;
        context.getClass();
        this.a = context;
        this.b = new NavContext(context);
        Sequence sequenceG = ts1.G(context, new v2((byte) 21));
        v2 v2Var = new v2((byte) 22);
        sequenceG.getClass();
        j90 j90Var = new j90(new zx(new a12(sequenceG, v2Var, (byte) 1), new vs1((byte) 0)));
        Activity activity = (Activity) (!j90Var.hasNext() ? null : j90Var.next());
        if (activity != null) {
            launchIntentForPackage = new Intent(context, activity.getClass());
        } else {
            launchIntentForPackage = context.getPackageManager().getLaunchIntentForPackage(context.getPackageName());
            if (launchIntentForPackage == null) {
                launchIntentForPackage = new Intent();
            }
        }
        launchIntentForPackage.addFlags(268468224);
        this.c = launchIntentForPackage;
        this.e = new ArrayList();
    }

    public final NavDestination a(int i) {
        cb cbVar = new cb();
        NavGraph navGraph = this.d;
        navGraph.getClass();
        cbVar.addLast(navGraph);
        while (!cbVar.isEmpty()) {
            NavDestination navDestination = (NavDestination) cbVar.removeFirst();
            if (navDestination.getId() == i) {
                return navDestination;
            }
            if (navDestination instanceof NavGraph) {
                Iterator<NavDestination> it = ((NavGraph) navDestination).iterator();
                while (it.hasNext()) {
                    cbVar.addLast(it.next());
                }
            }
        }
        return null;
    }

    public final NavDeepLinkBuilder addDestination(String str, Bundle bundle) {
        str.getClass();
        NavDestination.Companion.getClass();
        this.e.add(new p31("android-app://androidx.navigation/".concat(str).hashCode(), bundle));
        if (this.d != null) {
            b();
        }
        return this;
    }

    public final void b() {
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            int i2 = ((p31) obj).a;
            if (a(i2) == null) {
                NavDestination.Companion.getClass();
                StringBuilder sbV = b2.v("Navigation destination ", u31.a(this.b, i2), " cannot be found in the navigation graph ");
                sbV.append(this.d);
                throw new IllegalArgumentException(sbV.toString());
            }
        }
    }

    public final PendingIntent createPendingIntent() {
        Bundle bundle = this.f;
        int i = 0;
        int i2 = bundle != null ? px2.i(bundle) : 0;
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            p31 p31Var = (p31) obj;
            i2 = (i2 * 31) + p31Var.a;
            Bundle bundle2 = p31Var.b;
            Integer numValueOf = bundle2 != null ? Integer.valueOf(px2.i(bundle2)) : null;
            if (numValueOf != null) {
                i2 = (i2 * 31) + numValueOf.intValue();
            }
        }
        PendingIntent pendingIntent = createTaskStackBuilder().getPendingIntent(i2, 201326592);
        pendingIntent.getClass();
        return pendingIntent;
    }

    public final TaskStackBuilder createTaskStackBuilder() {
        NavDestination navDestination = null;
        if (this.d == null) {
            my1.k("You must call setGraph() before constructing the deep link");
            return null;
        }
        ArrayList arrayList = this.e;
        if (arrayList.isEmpty()) {
            my1.k("You must call setDestination() or addDestination() before constructing the deep link");
            return null;
        }
        ArrayList arrayList2 = new ArrayList();
        ArrayList<? extends Parcelable> arrayList3 = new ArrayList<>();
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            p31 p31Var = (p31) obj;
            int i2 = p31Var.a;
            Bundle bundle = p31Var.b;
            NavDestination navDestinationA = a(i2);
            if (navDestinationA == null) {
                NavDestination.Companion.getClass();
                StringBuilder sbV = b2.v("Navigation destination ", u31.a(this.b, i2), " cannot be found in the navigation graph ");
                sbV.append(this.d);
                throw new IllegalArgumentException(sbV.toString());
            }
            for (int i3 : navDestinationA.buildDeepLinkIds(navDestination)) {
                arrayList2.add(Integer.valueOf(i3));
                arrayList3.add(bundle);
            }
            navDestination = navDestinationA;
        }
        int[] iArrW = uo.W(arrayList2);
        Intent intent = this.c;
        intent.putExtra(NavController.KEY_DEEP_LINK_IDS, iArrW);
        intent.putParcelableArrayListExtra(NavController.KEY_DEEP_LINK_ARGS, arrayList3);
        TaskStackBuilder taskStackBuilderAddNextIntentWithParentStack = TaskStackBuilder.create(this.a).addNextIntentWithParentStack(new Intent(intent));
        taskStackBuilderAddNextIntentWithParentStack.getClass();
        int intentCount = taskStackBuilderAddNextIntentWithParentStack.getIntentCount();
        for (int i4 = 0; i4 < intentCount; i4++) {
            Intent intentEditIntentAt = taskStackBuilderAddNextIntentWithParentStack.editIntentAt(i4);
            if (intentEditIntentAt != null) {
                intentEditIntentAt.putExtra(NavController.KEY_DEEP_LINK_INTENT, intent);
            }
        }
        return taskStackBuilderAddNextIntentWithParentStack;
    }

    public final NavDeepLinkBuilder setArguments(Bundle bundle) {
        this.f = bundle;
        this.c.putExtra(NavController.KEY_DEEP_LINK_EXTRAS, bundle);
        return this;
    }

    public final NavDeepLinkBuilder setComponentName(Class<? extends Activity> cls) {
        cls.getClass();
        return setComponentName(new ComponentName(this.a, cls));
    }

    public final NavDeepLinkBuilder setDestination(String str, Bundle bundle) {
        str.getClass();
        ArrayList arrayList = this.e;
        arrayList.clear();
        NavDestination.Companion.getClass();
        arrayList.add(new p31("android-app://androidx.navigation/".concat(str).hashCode(), bundle));
        if (this.d != null) {
            b();
        }
        return this;
    }

    public final NavDeepLinkBuilder setGraph(int i) {
        return setGraph(new NavInflater(this.a, new q31()).inflate(i));
    }

    public final NavDeepLinkBuilder setComponentName(ComponentName componentName) {
        componentName.getClass();
        this.c.setComponent(componentName);
        return this;
    }

    public final NavDeepLinkBuilder setGraph(NavGraph navGraph) {
        navGraph.getClass();
        this.d = navGraph;
        b();
        return this;
    }

    public final NavDeepLinkBuilder addDestination(int i, Bundle bundle) {
        this.e.add(new p31(i, bundle));
        if (this.d != null) {
            b();
        }
        return this;
    }

    public final NavDeepLinkBuilder addDestination(String str) {
        str.getClass();
        return addDestination(str, (Bundle) null);
    }

    public final NavDeepLinkBuilder setDestination(int i, Bundle bundle) {
        ArrayList arrayList = this.e;
        arrayList.clear();
        arrayList.add(new p31(i, bundle));
        if (this.d != null) {
            b();
        }
        return this;
    }

    public final NavDeepLinkBuilder addDestination(int i) {
        return addDestination(i, (Bundle) null);
    }

    public final NavDeepLinkBuilder setDestination(String str) {
        str.getClass();
        return setDestination(str, (Bundle) null);
    }

    public final NavDeepLinkBuilder setDestination(int i) {
        return setDestination(i, (Bundle) null);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavDeepLinkBuilder(NavController navController) {
        this(navController.getContext());
        navController.getClass();
        this.d = navController.getGraph();
    }
}
