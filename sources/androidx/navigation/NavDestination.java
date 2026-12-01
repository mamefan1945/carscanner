package androidx.navigation;

import android.content.Context;
import android.content.res.TypedArray;
import android.net.Uri;
import android.os.Bundle;
import android.util.AttributeSet;
import androidx.collection.SparseArrayCompat;
import androidx.navigation.internal.NavContext;
import defpackage.ah2;
import defpackage.ao;
import defpackage.b2;
import defpackage.cb;
import defpackage.dn1;
import defpackage.fr;
import defpackage.gk1;
import defpackage.ia3;
import defpackage.im0;
import defpackage.j02;
import defpackage.jj1;
import defpackage.mi1;
import defpackage.n31;
import defpackage.ob;
import defpackage.px2;
import defpackage.qw1;
import defpackage.t31;
import defpackage.ts1;
import defpackage.ty1;
import defpackage.u31;
import defpackage.uo;
import defpackage.uy1;
import defpackage.v31;
import defpackage.vo;
import defpackage.w31;
import defpackage.wo;
import defpackage.wv0;
import defpackage.z40;
import defpackage.z51;
import defpackage.z91;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import kotlin.reflect.KClass;
import kotlin.sequences.Sequence;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class NavDestination {
    public static final u31 Companion = new u31();
    public static final LinkedHashMap f = new LinkedHashMap();
    public final String a;
    public final w31 b;
    public NavGraph c;
    public CharSequence d;
    public final SparseArrayCompat e;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class DeepLinkMatch implements Comparable<DeepLinkMatch> {
        public final NavDestination a;
        public final Bundle b;
        public final boolean c;
        public final int d;
        public final boolean e;
        public final int f;

        public DeepLinkMatch(NavDestination navDestination, Bundle bundle, boolean z, int i, boolean z2, int i2) {
            navDestination.getClass();
            this.a = navDestination;
            this.b = bundle;
            this.c = z;
            this.d = i;
            this.e = z2;
            this.f = i2;
        }

        @Override // java.lang.Comparable
        public int compareTo(DeepLinkMatch deepLinkMatch) {
            deepLinkMatch.getClass();
            boolean z = deepLinkMatch.e;
            boolean z2 = deepLinkMatch.c;
            Bundle bundle = deepLinkMatch.b;
            boolean z3 = this.c;
            if (z3 && !z2) {
                return 1;
            }
            if (!z3 && z2) {
                return -1;
            }
            int i = this.d - deepLinkMatch.d;
            if (i > 0) {
                return 1;
            }
            if (i < 0) {
                return -1;
            }
            Bundle bundle2 = this.b;
            if (bundle2 != null && bundle == null) {
                return 1;
            }
            if (bundle2 == null && bundle != null) {
                return -1;
            }
            if (bundle2 != null) {
                bundle2.getClass();
                int size = bundle2.size();
                bundle.getClass();
                int size2 = size - bundle.size();
                if (size2 > 0) {
                    return 1;
                }
                if (size2 < 0) {
                    return -1;
                }
            }
            boolean z4 = this.e;
            if (z4 && !z) {
                return 1;
            }
            if (z4 || !z) {
                return this.f - deepLinkMatch.f;
            }
            return -1;
        }

        public final NavDestination getDestination() {
            return this.a;
        }

        public final Bundle getMatchingArgs() {
            return this.b;
        }

        public final boolean hasMatchingArgs(Bundle bundle) {
            Bundle bundle2;
            if (bundle == null || (bundle2 = this.b) == null) {
                return false;
            }
            Set<String> setKeySet = bundle2.keySet();
            setKeySet.getClass();
            for (String str : setKeySet) {
                str.getClass();
                if (!bundle.containsKey(str)) {
                    return false;
                }
                NavArgument navArgument = this.a.getArguments().get(str);
                NavType<Object> type = navArgument != null ? navArgument.getType() : null;
                Object obj = type != null ? type.get(bundle2, str) : null;
                Object obj2 = type != null ? type.get(bundle, str) : null;
                if (type != null && !type.valueEquals(obj, obj2)) {
                    return false;
                }
            }
            return true;
        }
    }

    public NavDestination(String str) {
        str.getClass();
        this.a = str;
        this.b = new w31(this);
        this.e = new SparseArrayCompat(0, 1, null);
    }

    public static final Sequence<NavDestination> getHierarchy(NavDestination navDestination) {
        Companion.getClass();
        return u31.b(navDestination);
    }

    public static final <C> Class<? extends C> parseClassFromName(Context context, String str, Class<? extends C> cls) {
        String str2;
        Companion.getClass();
        context.getClass();
        str.getClass();
        cls.getClass();
        if (str.charAt(0) == '.') {
            str2 = context.getPackageName() + str;
        } else {
            str2 = str;
        }
        LinkedHashMap linkedHashMap = f;
        Class<? extends C> cls2 = (Class) linkedHashMap.get(str2);
        if (cls2 == null) {
            try {
                cls2 = (Class<? extends C>) Class.forName(str2, true, context.getClassLoader());
                linkedHashMap.put(str, cls2);
            } catch (ClassNotFoundException e) {
                throw new IllegalArgumentException(e);
            }
        }
        cls2.getClass();
        if (cls.isAssignableFrom(cls2)) {
            return cls2;
        }
        jj1.l(" must be a subclass of ", str2, cls);
        return null;
    }

    public static final <C> Class<? extends C> parseClassFromNameInternal(Context context, String str, Class<? extends C> cls) {
        Companion.getClass();
        context.getClass();
        str.getClass();
        cls.getClass();
        return parseClassFromName(context, str, cls);
    }

    public final void addArgument(String str, NavArgument navArgument) {
        str.getClass();
        navArgument.getClass();
        w31 w31Var = this.b;
        w31Var.getClass();
        w31Var.d.put(str, navArgument);
    }

    public final void addDeepLink(NavDeepLink navDeepLink) {
        navDeepLink.getClass();
        w31 w31Var = this.b;
        w31Var.getClass();
        ArrayList arrayListJ = vo.j(w31Var.d, new v31(navDeepLink, (byte) 0));
        if (arrayListJ.isEmpty()) {
            w31Var.c.add(navDeepLink);
        } else {
            t31.e("Deep link ", navDeepLink.getUriPattern(), " can't be used to open destination ", w31Var.a, ".\nFollowing required arguments are missing: ", arrayListJ);
        }
    }

    public final Bundle addInDefaultArgs(Bundle bundle) {
        LinkedHashMap linkedHashMap = this.b.d;
        if (bundle == null && linkedHashMap.isEmpty()) {
            return null;
        }
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        for (Map.Entry entry : linkedHashMap.entrySet()) {
            ((NavArgument) entry.getValue()).putDefaultValue((String) entry.getKey(), bundleA);
        }
        if (bundle != null) {
            bundleA.putAll(bundle);
            for (Map.Entry entry2 : linkedHashMap.entrySet()) {
                String str = (String) entry2.getKey();
                NavArgument navArgument = (NavArgument) entry2.getValue();
                navArgument.getClass();
                if (!navArgument.verify(str, bundleA)) {
                    StringBuilder sbV = b2.v("Wrong argument type for '", str, "' in argument savedState. ");
                    sbV.append(navArgument.getType().getName());
                    sbV.append(" expected.");
                    throw new IllegalArgumentException(sbV.toString().toString());
                }
            }
        }
        return bundleA;
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0022  */
    /* JADX WARN: Code duplicated, block: B:14:0x002e  */
    public final int[] buildDeepLinkIds(NavDestination navDestination) {
        cb cbVar = new cb();
        while (true) {
            NavGraph navGraph = this.c;
            if ((navDestination != null ? navDestination.c : null) != null) {
                NavGraph navGraph2 = navDestination.c;
                navGraph2.getClass();
                if (navGraph2.findNode(this.getId()) != this) {
                    if (navGraph != null || navGraph.getStartDestinationId() != this.getId()) {
                        cbVar.addFirst(this);
                    }
                    if (!im0.c(navGraph, navDestination) || navGraph == null) {
                        break;
                    }
                    this = navGraph;
                } else {
                    cbVar.addFirst(this);
                    break;
                }
            } else {
                if (navGraph != null) {
                    cbVar.addFirst(this);
                } else {
                    cbVar.addFirst(this);
                }
                if (!im0.c(navGraph, navDestination)) {
                    break;
                }
                this = navGraph;
            }
        }
        List listX = uo.X(cbVar);
        ArrayList arrayList = new ArrayList(wo.z(listX, 10));
        Iterator it = listX.iterator();
        while (it.hasNext()) {
            arrayList.add(Integer.valueOf(((NavDestination) it.next()).getId()));
        }
        return uo.W(arrayList);
    }

    public boolean equals(Object obj) {
        boolean z;
        boolean z2;
        if (this != obj) {
            if (obj != null && (obj instanceof NavDestination)) {
                ArrayList arrayList = this.b.c;
                NavDestination navDestination = (NavDestination) obj;
                SparseArrayCompat sparseArrayCompat = navDestination.e;
                boolean zEquals = arrayList.equals(navDestination.b.c);
                SparseArrayCompat sparseArrayCompat2 = this.e;
                if (sparseArrayCompat2.size() != sparseArrayCompat.size()) {
                    z = false;
                    break;
                }
                Iterator it = ((fr) ts1.F(new qw1(sparseArrayCompat2))).iterator();
                while (true) {
                    if (!it.hasNext()) {
                        z = true;
                        break;
                    }
                    int iIntValue = ((Number) it.next()).intValue();
                    if (!im0.c(sparseArrayCompat2.get(iIntValue), sparseArrayCompat.get(iIntValue))) {
                        z = false;
                        break;
                    }
                }
                if (getArguments().size() != navDestination.getArguments().size()) {
                    z2 = false;
                    break;
                }
                Map<String, NavArgument> arguments = getArguments();
                arguments.getClass();
                Set<Map.Entry<String, NavArgument>> setEntrySet = arguments.entrySet();
                setEntrySet.getClass();
                Iterator<T> it2 = setEntrySet.iterator();
                while (true) {
                    if (!it2.hasNext()) {
                        z2 = true;
                        break;
                    }
                    Map.Entry entry = (Map.Entry) it2.next();
                    if (!navDestination.getArguments().containsKey(entry.getKey()) || !im0.c(navDestination.getArguments().get(entry.getKey()), entry.getValue())) {
                        z2 = false;
                        break;
                    }
                }
                if (getId() != navDestination.getId() || !im0.c(getRoute(), navDestination.getRoute()) || !zEquals || !z || !z2) {
                }
            }
            return false;
        }
        return true;
    }

    public final String fillInLabel(Context context, Bundle bundle) {
        Map mapI;
        String strValueOf;
        context.getClass();
        CharSequence charSequence = this.d;
        if (charSequence == null) {
            return null;
        }
        Matcher matcher = Pattern.compile("\\{(.+?)\\}").matcher(charSequence);
        StringBuffer stringBuffer = new StringBuffer();
        if (bundle != null) {
            mapI = uy1.i(bundle);
        } else {
            mapI = z40.INSTANCE;
            mapI.getClass();
        }
        while (matcher.find()) {
            String strGroup = matcher.group(1);
            if (strGroup == null || !mapI.containsKey(strGroup)) {
                throw new IllegalArgumentException(("Could not find \"" + strGroup + "\" in " + bundle + " to fill label \"" + ((Object) charSequence) + '\"').toString());
            }
            matcher.appendReplacement(stringBuffer, "");
            NavArgument navArgument = getArguments().get(strGroup);
            NavType<Object> type = navArgument != null ? navArgument.getType() : null;
            NavType<Integer> navType = NavType.ReferenceType;
            if (im0.c(type, navType)) {
                bundle.getClass();
                Integer num = navType.get(bundle, strGroup);
                num.getClass();
                strValueOf = context.getString(num.intValue());
            } else {
                type.getClass();
                bundle.getClass();
                strValueOf = String.valueOf(type.get(bundle, strGroup));
            }
            strValueOf.getClass();
            stringBuffer.append(strValueOf);
        }
        matcher.appendTail(stringBuffer);
        return stringBuffer.toString();
    }

    public final NavAction getAction(int i) {
        SparseArrayCompat sparseArrayCompat = this.e;
        NavAction navAction = sparseArrayCompat.getIsEmpty() ? null : (NavAction) sparseArrayCompat.get(i);
        if (navAction != null) {
            return navAction;
        }
        NavGraph navGraph = this.c;
        if (navGraph != null) {
            return navGraph.getAction(i);
        }
        return null;
    }

    public final Map<String, NavArgument> getArguments() {
        return wv0.E(this.b.d);
    }

    public String getDisplayName() {
        String str = this.b.b;
        return str == null ? String.valueOf(getId()) : str;
    }

    public final int getId() {
        return this.b.e;
    }

    public final CharSequence getLabel() {
        return this.d;
    }

    public final String getNavigatorName() {
        return this.a;
    }

    public final NavGraph getParent() {
        return this.c;
    }

    public final String getRoute() {
        return this.b.f;
    }

    public boolean hasDeepLink(Uri uri) {
        uri.getClass();
        return hasDeepLink(new NavDeepLinkRequest(uri, null, null));
    }

    public final boolean hasRoute(String str, Bundle bundle) {
        str.getClass();
        w31 w31Var = this.b;
        w31Var.getClass();
        if (im0.c(w31Var.f, str)) {
            return true;
        }
        DeepLinkMatch deepLinkMatchA = w31Var.a(str);
        if (w31Var.a.equals(deepLinkMatchA != null ? deepLinkMatchA.getDestination() : null)) {
            return deepLinkMatchA.hasMatchingArgs(bundle);
        }
        return false;
    }

    public int hashCode() {
        int id = getId() * 31;
        String route = getRoute();
        int iHashCode = id + (route != null ? route.hashCode() : 0);
        ArrayList arrayList = this.b.c;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            NavDeepLink navDeepLink = (NavDeepLink) obj;
            int i2 = iHashCode * 31;
            String uriPattern = navDeepLink.getUriPattern();
            int iHashCode2 = (i2 + (uriPattern != null ? uriPattern.hashCode() : 0)) * 31;
            String action = navDeepLink.getAction();
            int iHashCode3 = (iHashCode2 + (action != null ? action.hashCode() : 0)) * 31;
            String mimeType = navDeepLink.getMimeType();
            iHashCode = iHashCode3 + (mimeType != null ? mimeType.hashCode() : 0);
        }
        SparseArrayCompat sparseArrayCompat = this.e;
        sparseArrayCompat.getClass();
        int i3 = 0;
        while (true) {
            if (!(i3 < sparseArrayCompat.size())) {
                break;
            }
            int i4 = i3 + 1;
            NavAction navAction = (NavAction) sparseArrayCompat.valueAt(i3);
            int destinationId = (navAction.getDestinationId() + (iHashCode * 31)) * 31;
            NavOptions navOptions = navAction.getNavOptions();
            int iHashCode4 = destinationId + (navOptions != null ? navOptions.hashCode() : 0);
            Bundle defaultArguments = navAction.getDefaultArguments();
            iHashCode = defaultArguments != null ? px2.i(defaultArguments) + (iHashCode4 * 31) : iHashCode4;
            i3 = i4;
        }
        for (String str : getArguments().keySet()) {
            int iHashCode5 = (str.hashCode() + (iHashCode * 31)) * 31;
            NavArgument navArgument = getArguments().get(str);
            iHashCode = (navArgument != null ? navArgument.hashCode() : 0) + iHashCode5;
        }
        return iHashCode;
    }

    public DeepLinkMatch matchDeepLink(NavDeepLinkRequest navDeepLinkRequest) {
        boolean zMatches;
        boolean zEquals;
        boolean zMatches2;
        gk1 gk1Var;
        ao aoVarA;
        navDeepLinkRequest.getClass();
        w31 w31Var = this.b;
        LinkedHashMap linkedHashMap = w31Var.d;
        ArrayList arrayList = w31Var.c;
        if (arrayList.isEmpty()) {
            return null;
        }
        int size = arrayList.size();
        DeepLinkMatch deepLinkMatch = null;
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            NavDeepLink navDeepLink = (NavDeepLink) obj;
            Uri uri = navDeepLinkRequest.getUri();
            navDeepLink.getClass();
            j02 j02Var = navDeepLink.f;
            Uri uri2 = navDeepLinkRequest.getUri();
            if (((gk1) j02Var.getValue()) == null) {
                zMatches = true;
            } else if (uri2 == null) {
                zMatches = false;
            } else {
                gk1 gk1Var2 = (gk1) j02Var.getValue();
                gk1Var2.getClass();
                String string = uri2.toString();
                string.getClass();
                zMatches = gk1Var2.a.matcher(string).matches();
            }
            if (zMatches) {
                String action = navDeepLinkRequest.getAction();
                String str = navDeepLink.b;
                if (str == null) {
                    zEquals = true;
                } else {
                    zEquals = action == null ? false : str.equals(action);
                }
                if (zEquals) {
                    String mimeType = navDeepLinkRequest.getMimeType();
                    if (navDeepLink.c == null) {
                        zMatches2 = true;
                    } else if (mimeType == null) {
                        zMatches2 = false;
                    } else {
                        gk1 gk1Var3 = (gk1) navDeepLink.o.getValue();
                        gk1Var3.getClass();
                        zMatches2 = gk1Var3.a.matcher(mimeType).matches();
                    }
                    if (zMatches2) {
                        Bundle matchingArguments = uri != null ? navDeepLink.getMatchingArguments(uri, linkedHashMap) : null;
                        int iB = navDeepLink.b(uri);
                        String action2 = navDeepLinkRequest.getAction();
                        boolean z = action2 != null && action2.equals(navDeepLink.getAction());
                        String mimeType2 = navDeepLinkRequest.getMimeType();
                        int mimeTypeMatchRating = mimeType2 != null ? navDeepLink.getMimeTypeMatchRating(mimeType2) : -1;
                        if (matchingArguments == null) {
                            if (z || mimeTypeMatchRating > -1) {
                                z40.INSTANCE.getClass();
                                Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                                if (uri != null && (gk1Var = (gk1) j02Var.getValue()) != null && (aoVarA = gk1Var.a(uri.toString())) != null) {
                                    navDeepLink.d(aoVarA, bundleA, linkedHashMap);
                                    if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                                        navDeepLink.e(uri, bundleA, linkedHashMap);
                                    }
                                }
                                if (vo.j(linkedHashMap, new n31(bundleA, (byte) 1)).isEmpty()) {
                                }
                            }
                        }
                        DeepLinkMatch deepLinkMatch2 = new DeepLinkMatch(w31Var.a, matchingArguments, navDeepLink.isExactDeepLink(), iB, z, mimeTypeMatchRating);
                        if (deepLinkMatch == null || deepLinkMatch2.compareTo(deepLinkMatch) > 0) {
                            deepLinkMatch = deepLinkMatch2;
                        }
                    }
                }
            }
        }
        return deepLinkMatch;
    }

    public final DeepLinkMatch matchRoute(String str) {
        str.getClass();
        return this.b.a(str);
    }

    public void onInflate(Context context, AttributeSet attributeSet) {
        context.getClass();
        attributeSet.getClass();
        TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, mi1.Navigator);
        typedArrayObtainAttributes.getClass();
        setRoute(typedArrayObtainAttributes.getString(mi1.Navigator_route));
        int i = mi1.Navigator_android_id;
        if (typedArrayObtainAttributes.hasValue(i)) {
            setId(typedArrayObtainAttributes.getResourceId(i, 0));
            u31 u31Var = Companion;
            NavContext navContext = new NavContext(context);
            int id = getId();
            u31Var.getClass();
            this.b.b = u31.a(navContext, id);
        }
        this.d = typedArrayObtainAttributes.getText(mi1.Navigator_android_label);
        typedArrayObtainAttributes.recycle();
    }

    public final void putAction(int i, NavAction navAction) {
        navAction.getClass();
        if (supportsActions()) {
            if (i != 0) {
                this.e.put(i, navAction);
                return;
            } else {
                jj1.h("Cannot have an action with actionId 0");
                return;
            }
        }
        throw new UnsupportedOperationException("Cannot add action " + i + " to " + this + " as it does not support actions, indicating that it is a terminal destination in your navigation graph and will never trigger actions.");
    }

    public final void removeAction(int i) {
        this.e.remove(i);
    }

    public final void removeArgument(String str) {
        str.getClass();
        w31 w31Var = this.b;
        w31Var.getClass();
        w31Var.d.remove(str);
    }

    public final void setId(int i) {
        w31 w31Var = this.b;
        w31Var.e = i;
        w31Var.b = null;
    }

    public final void setLabel(CharSequence charSequence) {
        this.d = charSequence;
    }

    public final void setParent(NavGraph navGraph) {
        this.c = navGraph;
    }

    public final void setRoute(String str) {
        w31 w31Var = this.b;
        if (str == null) {
            w31Var.e = 0;
            w31Var.b = null;
        } else {
            w31Var.getClass();
            if (ty1.x(str)) {
                jj1.h("Cannot have an empty route");
                return;
            }
            Companion.getClass();
            String strConcat = "android-app://androidx.navigation/".concat(str);
            ArrayList arrayListJ = vo.j(w31Var.d, new v31(new NavDeepLink(strConcat, null, null), (byte) 1));
            if (!arrayListJ.isEmpty()) {
                StringBuilder sbV = b2.v("Cannot set route \"", str, "\" for destination ");
                sbV.append(w31Var.a);
                sbV.append(". Following required arguments are missing: ");
                sbV.append(arrayListJ);
                throw new IllegalArgumentException(sbV.toString().toString());
            }
            w31Var.g = new j02(new ob(strConcat, (byte) 6));
            w31Var.e = strConcat.hashCode();
            w31Var.b = null;
        }
        w31Var.f = str;
    }

    public boolean supportsActions() {
        return true;
    }

    public String toString() {
        StringBuilder sb = new StringBuilder(getClass().getSimpleName());
        sb.append("(");
        String str = this.b.b;
        if (str == null) {
            sb.append("0x");
            sb.append(Integer.toHexString(getId()));
        } else {
            sb.append(str);
        }
        sb.append(")");
        String route = getRoute();
        if (route != null && !ty1.x(route)) {
            sb.append(" route=");
            sb.append(getRoute());
        }
        if (this.d != null) {
            sb.append(" label=");
            sb.append(this.d);
        }
        return sb.toString();
    }

    public boolean hasDeepLink(NavDeepLinkRequest navDeepLinkRequest) {
        navDeepLinkRequest.getClass();
        return matchDeepLink(navDeepLinkRequest) != null;
    }

    public static final String getDisplayName(NavContext navContext, int i) {
        Companion.getClass();
        return u31.a(navContext, i);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public NavDestination(Navigator<? extends NavDestination> navigator) {
        navigator.getClass();
        z51 z51Var = NavigatorProvider.Companion;
        Class<?> cls = navigator.getClass();
        z51Var.getClass();
        this(z51.a(cls));
    }

    public static final <T> boolean hasRoute(NavDestination navDestination, KClass<T> kClass) {
        Companion.getClass();
        navDestination.getClass();
        kClass.getClass();
        return dn1.a(ia3.g(kClass)) == navDestination.getId();
    }

    public final void addDeepLink(String str) {
        str.getClass();
        addDeepLink(new NavDeepLink(str, null, null));
    }

    public final void putAction(int i, int i2) {
        putAction(i, new NavAction(i2, null, null, 6, null));
    }

    public final int[] buildDeepLinkIds() {
        return buildDeepLinkIds(null);
    }
}
