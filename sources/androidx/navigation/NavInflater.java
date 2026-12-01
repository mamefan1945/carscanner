package androidx.navigation;

import android.content.Context;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.os.Bundle;
import android.util.AttributeSet;
import android.util.TypedValue;
import android.util.Xml;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import defpackage.ah2;
import defpackage.bz1;
import defpackage.c41;
import defpackage.f41;
import defpackage.jj1;
import defpackage.li1;
import defpackage.mi1;
import defpackage.z40;
import defpackage.z91;
import java.io.IOException;
import java.util.Arrays;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavInflater {
    public static final String APPLICATION_ID_PLACEHOLDER = "${applicationId}";
    public static final c41 Companion = new c41();
    public static final ThreadLocal c = new ThreadLocal();
    public final Context a;
    public final NavigatorProvider b;

    public NavInflater(Context context, NavigatorProvider navigatorProvider) {
        context.getClass();
        navigatorProvider.getClass();
        this.a = context;
        this.b = navigatorProvider;
    }

    public static NavArgument a(TypedArray typedArray, Resources resources, int i) throws XmlPullParserException {
        NavType<Integer> navTypeB;
        Object value;
        boolean z = false;
        boolean z2 = typedArray.getBoolean(mi1.NavArgument_nullable, false);
        ThreadLocal threadLocal = c;
        TypedValue typedValue = (TypedValue) threadLocal.get();
        if (typedValue == null) {
            typedValue = new TypedValue();
            threadLocal.set(typedValue);
        }
        String string = typedArray.getString(mi1.NavArgument_argType);
        if (string != null) {
            f41 f41Var = NavType.Companion;
            String resourcePackageName = resources.getResourcePackageName(i);
            f41Var.getClass();
            navTypeB = f41.a(string, resourcePackageName);
        } else {
            navTypeB = null;
        }
        int i2 = mi1.NavArgument_android_defaultValue;
        if (typedArray.getValue(i2, typedValue)) {
            NavType<Integer> navType = NavType.ReferenceType;
            int i3 = typedValue.resourceId;
            if (navTypeB == navType) {
                if (i3 != 0) {
                    value = Integer.valueOf(i3);
                } else {
                    if (typedValue.type != 16 || typedValue.data != 0) {
                        StringBuilder sb = new StringBuilder("unsupported value '");
                        sb.append((Object) typedValue.string);
                        String name = navTypeB.getName();
                        sb.append("' for ");
                        sb.append(name);
                        sb.append(". Must be a reference to a resource.");
                        throw new XmlPullParserException(sb.toString());
                    }
                    value = 0;
                }
            } else if (i3 != 0) {
                if (navTypeB != null) {
                    StringBuilder sb2 = new StringBuilder("unsupported value '");
                    sb2.append((Object) typedValue.string);
                    String name2 = navTypeB.getName();
                    String name3 = navType.getName();
                    sb2.append("' for ");
                    sb2.append(name2);
                    sb2.append(". You must use a \"");
                    sb2.append(name3);
                    sb2.append("\" type to reference other resources.");
                    throw new XmlPullParserException(sb2.toString());
                }
                value = Integer.valueOf(i3);
                navTypeB = navType;
            } else if (navTypeB == NavType.StringType) {
                value = typedArray.getString(i2);
            } else {
                int i4 = typedValue.type;
                if (i4 == 3) {
                    String string2 = typedValue.string.toString();
                    if (navTypeB == null) {
                        NavType.Companion.getClass();
                        navTypeB = f41.b(string2);
                    }
                    value = navTypeB.parseValue(string2);
                } else if (i4 == 4) {
                    c41 c41Var = Companion;
                    NavType<Float> navType2 = NavType.FloatType;
                    c41Var.getClass();
                    navTypeB = c41.a(typedValue, navTypeB, navType2, string, TypedValues.Custom.S_FLOAT);
                    value = Float.valueOf(typedValue.getFloat());
                } else if (i4 == 5) {
                    c41 c41Var2 = Companion;
                    NavType<Integer> navType3 = NavType.IntType;
                    c41Var2.getClass();
                    navTypeB = c41.a(typedValue, navTypeB, navType3, string, TypedValues.Custom.S_DIMENSION);
                    value = Integer.valueOf((int) typedValue.getDimension(resources.getDisplayMetrics()));
                } else if (i4 == 18) {
                    c41 c41Var3 = Companion;
                    NavType<Boolean> navType4 = NavType.BoolType;
                    c41Var3.getClass();
                    navTypeB = c41.a(typedValue, navTypeB, navType4, string, TypedValues.Custom.S_BOOLEAN);
                    value = Boolean.valueOf(typedValue.data != 0);
                } else {
                    if (i4 < 16 || i4 > 31) {
                        throw new XmlPullParserException("unsupported argument type " + typedValue.type);
                    }
                    NavType<Float> navType5 = NavType.FloatType;
                    if (navTypeB == navType5) {
                        Companion.getClass();
                        navTypeB = c41.a(typedValue, navTypeB, navType5, string, TypedValues.Custom.S_FLOAT);
                        value = Float.valueOf(typedValue.data);
                    } else {
                        c41 c41Var4 = Companion;
                        NavType<Integer> navType6 = NavType.IntType;
                        c41Var4.getClass();
                        navTypeB = c41.a(typedValue, navTypeB, navType6, string, TypedValues.Custom.S_INT);
                        value = Integer.valueOf(typedValue.data);
                    }
                }
            }
        } else {
            value = null;
        }
        if (value != null) {
            z = true;
        } else {
            value = null;
        }
        NavType<Integer> navTypeC = navTypeB != null ? navTypeB : null;
        if (navTypeC == null) {
            NavType.Companion.getClass();
            navTypeC = f41.c(value);
        }
        return new NavArgument(navTypeC, z2, value, z);
    }

    private final NavDestination inflate(Resources resources, XmlResourceParser xmlResourceParser, AttributeSet attributeSet, int i) throws XmlPullParserException, IOException {
        int depth;
        String strS;
        String strS2;
        Context context;
        String name = xmlResourceParser.getName();
        name.getClass();
        NavDestination navDestinationCreateDestination = this.b.getNavigator(name).createDestination();
        Context context2 = this.a;
        navDestinationCreateDestination.onInflate(context2, attributeSet);
        int i2 = 1;
        int depth2 = xmlResourceParser.getDepth() + 1;
        while (true) {
            int next = xmlResourceParser.next();
            if (next == i2 || ((depth = xmlResourceParser.getDepth()) < depth2 && next == 3)) {
                break;
            }
            if (next == 2 && depth <= depth2) {
                String name2 = xmlResourceParser.getName();
                if ("argument".equals(name2)) {
                    TypedArray typedArrayObtainAttributes = resources.obtainAttributes(attributeSet, mi1.NavArgument);
                    typedArrayObtainAttributes.getClass();
                    String string = typedArrayObtainAttributes.getString(mi1.NavArgument_android_name);
                    if (string == null) {
                        throw new XmlPullParserException("Arguments must have a name");
                    }
                    navDestinationCreateDestination.addArgument(string, a(typedArrayObtainAttributes, resources, i));
                    typedArrayObtainAttributes.recycle();
                } else if ("deepLink".equals(name2)) {
                    TypedArray typedArrayObtainAttributes2 = resources.obtainAttributes(attributeSet, mi1.NavDeepLink);
                    typedArrayObtainAttributes2.getClass();
                    String string2 = typedArrayObtainAttributes2.getString(mi1.NavDeepLink_uri);
                    String string3 = typedArrayObtainAttributes2.getString(mi1.NavDeepLink_action);
                    String string4 = typedArrayObtainAttributes2.getString(mi1.NavDeepLink_mimeType);
                    if ((string2 == null || string2.length() == 0) && ((string3 == null || string3.length() == 0) && (string4 == null || string4.length() == 0))) {
                        throw new XmlPullParserException("Every <deepLink> must include at least one of app:uri, app:action, or app:mimeType");
                    }
                    String strS3 = null;
                    if (string2 != null) {
                        String packageName = context2.getPackageName();
                        packageName.getClass();
                        strS = bz1.s(string2, APPLICATION_ID_PLACEHOLDER, packageName);
                    } else {
                        strS = null;
                    }
                    if (string3 == null || string3.length() == 0) {
                        strS2 = null;
                    } else {
                        String packageName2 = context2.getPackageName();
                        packageName2.getClass();
                        strS2 = bz1.s(string3, APPLICATION_ID_PLACEHOLDER, packageName2);
                        if (strS2.length() <= 0) {
                            jj1.h("The NavDeepLink cannot have an empty action.");
                            return null;
                        }
                    }
                    if (string4 != null) {
                        String packageName3 = context2.getPackageName();
                        packageName3.getClass();
                        strS3 = bz1.s(string4, APPLICATION_ID_PLACEHOLDER, packageName3);
                    }
                    navDestinationCreateDestination.addDeepLink(new NavDeepLink(strS, strS2, strS3));
                    typedArrayObtainAttributes2.recycle();
                } else {
                    if ("action".equals(name2)) {
                        int[] iArr = mi1.NavAction;
                        iArr.getClass();
                        TypedArray typedArrayObtainStyledAttributes = context2.obtainStyledAttributes(attributeSet, iArr, 0, 0);
                        int resourceId = typedArrayObtainStyledAttributes.getResourceId(mi1.NavAction_android_id, 0);
                        NavAction navAction = new NavAction(typedArrayObtainStyledAttributes.getResourceId(mi1.NavAction_destination, 0), null, null, 6, null);
                        navAction.setNavOptions(new NavOptions(typedArrayObtainStyledAttributes.getBoolean(mi1.NavAction_launchSingleTop, false), typedArrayObtainStyledAttributes.getBoolean(mi1.NavAction_restoreState, false), typedArrayObtainStyledAttributes.getResourceId(mi1.NavAction_popUpTo, -1), typedArrayObtainStyledAttributes.getBoolean(mi1.NavAction_popUpToInclusive, false), typedArrayObtainStyledAttributes.getBoolean(mi1.NavAction_popUpToSaveState, false), typedArrayObtainStyledAttributes.getResourceId(mi1.NavAction_enterAnim, -1), typedArrayObtainStyledAttributes.getResourceId(mi1.NavAction_exitAnim, -1), typedArrayObtainStyledAttributes.getResourceId(mi1.NavAction_popEnterAnim, -1), typedArrayObtainStyledAttributes.getResourceId(mi1.NavAction_popExitAnim, -1)));
                        z40.INSTANCE.getClass();
                        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                        int depth3 = xmlResourceParser.getDepth() + i2;
                        while (true) {
                            int next2 = xmlResourceParser.next();
                            if (next2 == i2) {
                                context = context2;
                                break;
                            }
                            int depth4 = xmlResourceParser.getDepth();
                            context = context2;
                            if (depth4 < depth3 && next2 == 3) {
                                break;
                            }
                            if (next2 == 2 && depth4 <= depth3 && "argument".equals(xmlResourceParser.getName())) {
                                TypedArray typedArrayObtainAttributes3 = resources.obtainAttributes(attributeSet, mi1.NavArgument);
                                typedArrayObtainAttributes3.getClass();
                                String string5 = typedArrayObtainAttributes3.getString(mi1.NavArgument_android_name);
                                if (string5 == null) {
                                    throw new XmlPullParserException("Arguments must have a name");
                                }
                                NavArgument navArgumentA = a(typedArrayObtainAttributes3, resources, i);
                                if (navArgumentA.isDefaultValuePresent()) {
                                    navArgumentA.putDefaultValue(string5, bundleA);
                                }
                                typedArrayObtainAttributes3.recycle();
                            }
                            context2 = context;
                            i2 = 1;
                        }
                        if (!bundleA.isEmpty()) {
                            navAction.setDefaultArguments(bundleA);
                        }
                        navDestinationCreateDestination.putAction(resourceId, navAction);
                        typedArrayObtainStyledAttributes.recycle();
                    } else {
                        context = context2;
                        if ("include".equals(name2) && (navDestinationCreateDestination instanceof NavGraph)) {
                            TypedArray typedArrayObtainAttributes4 = resources.obtainAttributes(attributeSet, li1.NavInclude);
                            typedArrayObtainAttributes4.getClass();
                            ((NavGraph) navDestinationCreateDestination).addDestination(inflate(typedArrayObtainAttributes4.getResourceId(li1.NavInclude_graph, 0)));
                            typedArrayObtainAttributes4.recycle();
                        } else if (navDestinationCreateDestination instanceof NavGraph) {
                            ((NavGraph) navDestinationCreateDestination).addDestination(inflate(resources, xmlResourceParser, attributeSet, i));
                        }
                    }
                    context2 = context;
                    i2 = 1;
                }
            }
        }
        return navDestinationCreateDestination;
    }

    public final NavGraph inflate(int i) {
        int next;
        Resources resources = this.a.getResources();
        XmlResourceParser xml = resources.getXml(i);
        xml.getClass();
        AttributeSet attributeSetAsAttributeSet = Xml.asAttributeSet(xml);
        do {
            try {
                try {
                    next = xml.next();
                    if (next == 2) {
                        break;
                    }
                } catch (Exception e) {
                    throw new RuntimeException("Exception inflating " + resources.getResourceName(i) + " line " + xml.getLineNumber(), e);
                }
            } catch (Throwable th) {
                xml.close();
                throw th;
            }
        } while (next != 1);
        if (next == 2) {
            String name = xml.getName();
            attributeSetAsAttributeSet.getClass();
            NavDestination navDestinationInflate = inflate(resources, xml, attributeSetAsAttributeSet, i);
            if (navDestinationInflate instanceof NavGraph) {
                NavGraph navGraph = (NavGraph) navDestinationInflate;
                xml.close();
                return navGraph;
            }
            throw new IllegalArgumentException(("Root element <" + name + "> did not inflate into a NavGraph").toString());
        }
        throw new XmlPullParserException("No start tag found");
    }
}
