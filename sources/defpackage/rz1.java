package defpackage;

import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.util.AttributeSet;
import android.util.Log;
import android.util.Xml;
import android.view.InflateException;
import android.view.Menu;
import android.view.MenuInflater;
import android.view.SubMenu;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.core.view.ActionProvider;
import java.io.IOException;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rz1 extends MenuInflater {
    public static final Class[] e;
    public static final Class[] f;
    public final Object[] a;
    public final Object[] b;
    public final Context c;
    public Object d;

    static {
        Class[] clsArr = {Context.class};
        e = clsArr;
        f = clsArr;
    }

    public rz1(Context context) {
        super(context);
        this.c = context;
        Object[] objArr = {context};
        this.a = objArr;
        this.b = objArr;
    }

    public static Object a(Object obj) {
        return (!(obj instanceof Activity) && (obj instanceof ContextWrapper)) ? a(((ContextWrapper) obj).getBaseContext()) : obj;
    }

    /* JADX WARN: Code duplicated, block: B:19:0x0048  */
    public final void b(XmlPullParser xmlPullParser, AttributeSet attributeSet, Menu menu) throws XmlPullParserException, IOException {
        int i;
        XmlPullParser xmlPullParser2;
        qz1 qz1Var = new qz1(this, menu);
        int eventType = xmlPullParser.getEventType();
        do {
            i = 2;
            if (eventType == 2) {
                String name = xmlPullParser.getName();
                if (name.equals("menu")) {
                    eventType = xmlPullParser.next();
                    break;
                } else {
                    t31.b("Expecting menu, got ".concat(name));
                    return;
                }
            }
            eventType = xmlPullParser.next();
        } while (eventType != 1);
        boolean z = false;
        boolean z2 = false;
        String str = null;
        while (!z) {
            if (eventType == 1) {
                t31.b("Unexpected end of document");
                return;
            }
            Menu menu2 = qz1Var.a;
            if (eventType != i) {
                if (eventType != 3) {
                    xmlPullParser2 = xmlPullParser;
                } else {
                    String name2 = xmlPullParser.getName();
                    if (z2 && name2.equals(str)) {
                        xmlPullParser2 = xmlPullParser;
                        z2 = false;
                        str = null;
                    } else {
                        if (name2.equals("group")) {
                            qz1Var.b = 0;
                            qz1Var.c = 0;
                            qz1Var.d = 0;
                            qz1Var.e = 0;
                            qz1Var.f = true;
                            qz1Var.g = true;
                        } else if (name2.equals("item")) {
                            if (!qz1Var.h) {
                                ActionProvider actionProvider = qz1Var.z;
                                if (actionProvider == null || !actionProvider.hasSubMenu()) {
                                    qz1Var.h = true;
                                    qz1Var.b(menu2.add(qz1Var.b, qz1Var.i, qz1Var.j, qz1Var.k));
                                } else {
                                    qz1Var.h = true;
                                    qz1Var.b(menu2.addSubMenu(qz1Var.b, qz1Var.i, qz1Var.j, qz1Var.k).getItem());
                                }
                            }
                        } else if (name2.equals("menu")) {
                            xmlPullParser2 = xmlPullParser;
                            z = true;
                        }
                        xmlPullParser2 = xmlPullParser;
                    }
                }
            } else if (z2) {
                xmlPullParser2 = xmlPullParser;
            } else {
                String name3 = xmlPullParser.getName();
                boolean zEquals = name3.equals("group");
                Context context = this.c;
                if (zEquals) {
                    TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, ni1.MenuGroup);
                    qz1Var.b = typedArrayObtainStyledAttributes.getResourceId(ni1.MenuGroup_android_id, 0);
                    qz1Var.c = typedArrayObtainStyledAttributes.getInt(ni1.MenuGroup_android_menuCategory, 0);
                    qz1Var.d = typedArrayObtainStyledAttributes.getInt(ni1.MenuGroup_android_orderInCategory, 0);
                    qz1Var.e = typedArrayObtainStyledAttributes.getInt(ni1.MenuGroup_android_checkableBehavior, 0);
                    qz1Var.f = typedArrayObtainStyledAttributes.getBoolean(ni1.MenuGroup_android_visible, true);
                    qz1Var.g = typedArrayObtainStyledAttributes.getBoolean(ni1.MenuGroup_android_enabled, true);
                    typedArrayObtainStyledAttributes.recycle();
                } else if (name3.equals("item")) {
                    a32 a32VarE = a32.e(context, attributeSet, ni1.MenuItem);
                    int i2 = ni1.MenuItem_android_id;
                    TypedArray typedArray = a32VarE.b;
                    qz1Var.i = typedArray.getResourceId(i2, 0);
                    qz1Var.j = (typedArray.getInt(ni1.MenuItem_android_menuCategory, qz1Var.c) & oz1.CATEGORY_MASK) | (typedArray.getInt(ni1.MenuItem_android_orderInCategory, qz1Var.d) & 65535);
                    qz1Var.k = typedArray.getText(ni1.MenuItem_android_title);
                    qz1Var.l = typedArray.getText(ni1.MenuItem_android_titleCondensed);
                    qz1Var.m = typedArray.getResourceId(ni1.MenuItem_android_icon, 0);
                    String string = typedArray.getString(ni1.MenuItem_android_alphabeticShortcut);
                    qz1Var.n = string == null ? (char) 0 : string.charAt(0);
                    qz1Var.o = typedArray.getInt(ni1.MenuItem_alphabeticModifiers, 4096);
                    String string2 = typedArray.getString(ni1.MenuItem_android_numericShortcut);
                    qz1Var.p = string2 == null ? (char) 0 : string2.charAt(0);
                    qz1Var.q = typedArray.getInt(ni1.MenuItem_numericModifiers, 4096);
                    int i3 = ni1.MenuItem_android_checkable;
                    if (typedArray.hasValue(i3)) {
                        qz1Var.r = typedArray.getBoolean(i3, false) ? 1 : 0;
                    } else {
                        qz1Var.r = qz1Var.e;
                    }
                    qz1Var.s = typedArray.getBoolean(ni1.MenuItem_android_checked, false);
                    qz1Var.t = typedArray.getBoolean(ni1.MenuItem_android_visible, qz1Var.f);
                    qz1Var.u = typedArray.getBoolean(ni1.MenuItem_android_enabled, qz1Var.g);
                    qz1Var.v = typedArray.getInt(ni1.MenuItem_showAsAction, -1);
                    qz1Var.y = typedArray.getString(ni1.MenuItem_android_onClick);
                    qz1Var.w = typedArray.getResourceId(ni1.MenuItem_actionLayout, 0);
                    qz1Var.x = typedArray.getString(ni1.MenuItem_actionViewClass);
                    String string3 = typedArray.getString(ni1.MenuItem_actionProviderClass);
                    boolean z3 = string3 != null;
                    if (z3 && qz1Var.w == 0 && qz1Var.x == null) {
                        qz1Var.z = (ActionProvider) qz1Var.a(string3, f, this.b);
                    } else {
                        if (z3) {
                            Log.w("SupportMenuInflater", "Ignoring attribute 'actionProviderClass'. Action view already specified.");
                        }
                        qz1Var.z = null;
                    }
                    qz1Var.A = typedArray.getText(ni1.MenuItem_contentDescription);
                    qz1Var.B = typedArray.getText(ni1.MenuItem_tooltipText);
                    int i4 = ni1.MenuItem_iconTintMode;
                    if (typedArray.hasValue(i4)) {
                        qz1Var.D = v00.c(typedArray.getInt(i4, -1), qz1Var.D);
                    } else {
                        qz1Var.D = null;
                    }
                    int i5 = ni1.MenuItem_iconTint;
                    if (typedArray.hasValue(i5)) {
                        qz1Var.C = a32VarE.a(i5);
                    } else {
                        qz1Var.C = null;
                    }
                    a32VarE.g();
                    qz1Var.h = false;
                } else if (name3.equals("menu")) {
                    qz1Var.h = true;
                    SubMenu subMenuAddSubMenu = menu2.addSubMenu(qz1Var.b, qz1Var.i, qz1Var.j, qz1Var.k);
                    qz1Var.b(subMenuAddSubMenu.getItem());
                    xmlPullParser2 = xmlPullParser;
                    b(xmlPullParser2, attributeSet, subMenuAddSubMenu);
                } else {
                    xmlPullParser2 = xmlPullParser;
                    str = name3;
                    z2 = true;
                }
                xmlPullParser2 = xmlPullParser;
            }
            eventType = xmlPullParser2.next();
            i = 2;
            z = z;
            z2 = z2;
        }
    }

    @Override // android.view.MenuInflater
    public final void inflate(int i, Menu menu) {
        if (!(menu instanceof oz1)) {
            super.inflate(i, menu);
            return;
        }
        XmlResourceParser layout = null;
        boolean z = false;
        try {
            try {
                layout = this.c.getResources().getLayout(i);
                AttributeSet attributeSetAsAttributeSet = Xml.asAttributeSet(layout);
                if (menu instanceof MenuBuilder) {
                    MenuBuilder menuBuilder = (MenuBuilder) menu;
                    if (menuBuilder.isDispatchingItemsChanged()) {
                        menuBuilder.stopDispatchingItemsChanged();
                        z = true;
                    }
                }
                b(layout, attributeSetAsAttributeSet, menu);
                if (z) {
                    ((MenuBuilder) menu).startDispatchingItemsChanged();
                }
                layout.close();
            } catch (IOException e2) {
                throw new InflateException("Error inflating menu XML", e2);
            } catch (XmlPullParserException e3) {
                throw new InflateException("Error inflating menu XML", e3);
            }
        } catch (Throwable th) {
            if (z) {
                ((MenuBuilder) menu).startDispatchingItemsChanged();
            }
            if (layout != null) {
                layout.close();
            }
            throw th;
        }
    }
}
