package defpackage;

import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.view.View;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.lifecycle.y;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.NavGraph;
import androidx.navigation.fragment.FragmentNavigator;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteStatement;
import androidx.work.Data;
import java.lang.ref.WeakReference;
import java.util.Arrays;
import java.util.Map;
import kotlin.coroutines.g;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class v2 implements Function1 {
    public final /* synthetic */ byte a;

    public /* synthetic */ v2(byte b) {
        this.a = b;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        boolean z = true;
        switch (this.a) {
            case 0:
                Context context = (Context) obj;
                context.getClass();
                if (context instanceof ContextWrapper) {
                    return ((ContextWrapper) context).getBaseContext();
                }
                return null;
            case 1:
                SupportSQLiteStatement supportSQLiteStatement = (SupportSQLiteStatement) obj;
                supportSQLiteStatement.getClass();
                return Integer.valueOf(supportSQLiteStatement.j());
            case 2:
                SupportSQLiteStatement supportSQLiteStatement2 = (SupportSQLiteStatement) obj;
                supportSQLiteStatement2.getClass();
                return Long.valueOf(supportSQLiteStatement2.E());
            case 3:
                SupportSQLiteStatement supportSQLiteStatement3 = (SupportSQLiteStatement) obj;
                supportSQLiteStatement3.getClass();
                supportSQLiteStatement3.b();
                return w82.INSTANCE;
            case 4:
                g gVar = (g) obj;
                if (gVar instanceof at) {
                    return (at) gVar;
                }
                return null;
            case 5:
                Map.Entry entry = (Map.Entry) obj;
                Data.Companion companion = Data.Companion;
                entry.getClass();
                String str = (String) entry.getKey();
                Object value = entry.getValue();
                StringBuilder sb = new StringBuilder();
                sb.append(str);
                sb.append(" : ");
                if (value instanceof Object[]) {
                    value = Arrays.toString((Object[]) value);
                    value.getClass();
                }
                sb.append(value);
                return sb.toString();
            case 6:
                g gVar2 = (g) obj;
                if (gVar2 instanceof f70) {
                    return (f70) gVar2;
                }
                return null;
            case 7:
                return obj;
            case 8:
                ((CreationExtras) obj).getClass();
                return new FragmentNavigator.a();
            case 9:
                return Boolean.valueOf(((Character) obj).charValue() == '-');
            case 10:
                return Boolean.valueOf(((Character) obj).charValue() == '-');
            case 11:
                char cCharValue = ((Character) obj).charValue();
                if (cCharValue != 'T' && cCharValue != 't') {
                    z = false;
                }
                return Boolean.valueOf(z);
            case 12:
                return Boolean.valueOf(((Character) obj).charValue() == ':');
            case 13:
                return Boolean.valueOf(((Character) obj).charValue() == ':');
            case 14:
                char cCharValue2 = ((Character) obj).charValue();
                return Boolean.valueOf('0' <= cCharValue2 && cCharValue2 < ':');
            case 15:
                CreationExtras creationExtras = (CreationExtras) obj;
                creationExtras.getClass();
                return new u21(y.a(creationExtras));
            case 16:
                Context context2 = (Context) obj;
                context2.getClass();
                if (context2 instanceof ContextWrapper) {
                    return ((ContextWrapper) context2).getBaseContext();
                }
                return null;
            case 17:
                NavDestination navDestination = (NavDestination) obj;
                navDestination.getClass();
                NavGraph parent = navDestination.getParent();
                if (parent == null || parent.getStartDestinationId() != navDestination.getId()) {
                    return null;
                }
                return navDestination.getParent();
            case 18:
                NavDestination navDestination2 = (NavDestination) obj;
                navDestination2.getClass();
                NavGraph parent2 = navDestination2.getParent();
                if (parent2 == null || parent2.getStartDestinationId() != navDestination2.getId()) {
                    return null;
                }
                return navDestination2.getParent();
            case 19:
                NavDestination navDestination3 = (NavDestination) obj;
                navDestination3.getClass();
                return Integer.valueOf(navDestination3.getId());
            case 20:
                ((CreationExtras) obj).getClass();
                return new k31();
            case 21:
                Context context3 = (Context) obj;
                context3.getClass();
                ContextWrapper contextWrapper = context3 instanceof ContextWrapper ? (ContextWrapper) context3 : null;
                if (contextWrapper != null) {
                    return contextWrapper.getBaseContext();
                }
                return null;
            case 22:
                Context context4 = (Context) obj;
                context4.getClass();
                if (context4 instanceof Activity) {
                    return (Activity) context4;
                }
                return null;
            case 23:
                NavDestination navDestination4 = (NavDestination) obj;
                navDestination4.getClass();
                return navDestination4.getParent();
            case 24:
                NavDestination navDestination5 = (NavDestination) obj;
                navDestination5.getClass();
                if (!(navDestination5 instanceof NavGraph)) {
                    return null;
                }
                NavGraph navGraph = (NavGraph) navDestination5;
                return navGraph.findNode(navGraph.getStartDestinationId());
            case 25:
                NavDestination navDestination6 = (NavDestination) obj;
                navDestination6.getClass();
                String route = navDestination6.getRoute();
                route.getClass();
                return route;
            case 26:
                View view = (View) obj;
                view.getClass();
                Object parent3 = view.getParent();
                if (parent3 instanceof View) {
                    return (View) parent3;
                }
                return null;
            case 27:
                View view2 = (View) obj;
                view2.getClass();
                o41.INSTANCE.getClass();
                Object tag = view2.getTag(hg1.nav_controller_view_tag);
                if (tag instanceof WeakReference) {
                    return (NavController) ((WeakReference) tag).get();
                }
                if (tag instanceof NavController) {
                    return (NavController) tag;
                }
                return null;
            case 28:
                Long l = (Long) obj;
                return Long.valueOf(l != null ? l.longValue() : 0L);
            default:
                ((SQLiteStatement) obj).getClass();
                return w82.INSTANCE;
        }
    }
}
