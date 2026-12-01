package defpackage;

import androidx.car.app.model.Action;
import androidx.car.app.model.CarColor;
import androidx.car.app.model.CarText;
import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d2 {
    public static final d2 ACTIONS_CONSTRAINTS_BODY;
    public static final d2 ACTIONS_CONSTRAINTS_BODY_WITH_PRIMARY_ACTION;
    public static final d2 ACTIONS_CONSTRAINTS_CONVERSATION_ITEM;
    public static final d2 ACTIONS_CONSTRAINTS_FAB;
    public static final d2 ACTIONS_CONSTRAINTS_HEADER;
    public static final d2 ACTIONS_CONSTRAINTS_MAP;
    public static final d2 ACTIONS_CONSTRAINTS_MULTI_HEADER;
    public static final d2 ACTIONS_CONSTRAINTS_NAVIGATION;
    public static final d2 ACTIONS_CONSTRAINTS_ROW;
    public static final d2 ACTIONS_CONSTRAINTS_SIMPLE;
    public static final d2 ACTIONS_CONSTRAINTS_TABS;
    public final int a;
    public final boolean b;
    public final byte c;
    public final boolean d;
    public final boolean e;
    public final boolean f;
    public final boolean g;
    public final zj h;
    public final HashSet i;
    public final HashSet j;
    public final HashSet k;

    static {
        c2 c2Var = new c2();
        c2Var.d = 1;
        c2Var.g = true;
        c2Var.i = false;
        d2 d2Var = new d2(c2Var);
        ACTIONS_CONSTRAINTS_HEADER = d2Var;
        c2 c2Var2 = new c2();
        c2Var2.d = 2;
        c2Var2.g = true;
        c2Var2.i = true;
        ACTIONS_CONSTRAINTS_MULTI_HEADER = new d2(c2Var2);
        c2 c2Var3 = new c2();
        c2Var3.k = zj.CONSERVATIVE;
        c2Var3.d = 2;
        d2 d2Var2 = new d2(c2Var3);
        c2 c2Var4 = new c2(d2Var2);
        zj zjVar = zj.COLOR_ONLY;
        c2Var4.k = zjVar;
        c2Var4.f = (byte) 2;
        c2Var4.i = true;
        ACTIONS_CONSTRAINTS_BODY = new d2(c2Var4);
        c2 c2Var5 = new c2(d2Var2);
        c2Var5.k = zjVar;
        c2Var5.f = (byte) 2;
        c2Var5.e = true;
        c2Var5.i = true;
        ACTIONS_CONSTRAINTS_BODY_WITH_PRIMARY_ACTION = new d2(c2Var5);
        c2 c2Var6 = new c2(d2Var2);
        c2Var6.f = (byte) 1;
        c2Var6.k = zj.TEXT_ONLY;
        c2Var6.i = true;
        c2Var6.j = true;
        ACTIONS_CONSTRAINTS_SIMPLE = new d2(c2Var6);
        c2 c2Var7 = new c2(d2Var2);
        c2Var7.d = 4;
        c2Var7.f = (byte) 4;
        c2Var7.e = true;
        c2Var7.k = zj.TEXT_AND_ICON;
        c2Var7.i = true;
        c2Var7.j = true;
        ACTIONS_CONSTRAINTS_NAVIGATION = new d2(c2Var7);
        c2 c2Var8 = new c2(d2Var2);
        c2Var8.d = 4;
        c2Var8.e = true;
        c2Var8.i = true;
        c2Var8.j = true;
        ACTIONS_CONSTRAINTS_MAP = new d2(c2Var8);
        c2 c2Var9 = new c2();
        c2Var9.d = 2;
        c2Var9.f = (byte) 2;
        c2Var9.e = true;
        c2Var9.c.add(1);
        c2Var9.i = true;
        ACTIONS_CONSTRAINTS_ROW = new d2(c2Var9);
        c2 c2Var10 = new c2();
        c2Var10.d = 1;
        c2Var10.f = (byte) 1;
        c2Var10.c.add(1);
        c2Var10.g = true;
        c2Var10.i = true;
        ACTIONS_CONSTRAINTS_CONVERSATION_ITEM = new d2(c2Var10);
        c2 c2Var11 = new c2();
        c2Var11.d = 2;
        HashSet hashSet = c2Var11.c;
        hashSet.add(1);
        hashSet.add(Integer.valueOf(Action.TYPE_COMPOSE_MESSAGE));
        c2Var11.g = true;
        c2Var11.h = true;
        c2Var11.i = true;
        ACTIONS_CONSTRAINTS_FAB = new d2(c2Var11);
        c2 c2Var12 = new c2(d2Var);
        c2Var12.a.add(Integer.valueOf(Action.TYPE_APP_ICON));
        ACTIONS_CONSTRAINTS_TABS = new d2(c2Var12);
    }

    public d2(c2 c2Var) {
        int i = c2Var.d;
        this.a = i;
        this.b = c2Var.e;
        this.c = c2Var.f;
        this.h = c2Var.k;
        this.d = c2Var.g;
        this.e = c2Var.h;
        this.f = c2Var.i;
        this.g = c2Var.j;
        HashSet hashSet = new HashSet(c2Var.a);
        this.i = hashSet;
        HashSet hashSet2 = new HashSet(c2Var.c);
        this.k = hashSet2;
        HashSet hashSet3 = c2Var.b;
        HashSet hashSet4 = new HashSet(hashSet3);
        hashSet4.retainAll(hashSet);
        if (!hashSet4.isEmpty()) {
            jj1.h("Disallowed action types cannot also be in the required set");
            throw null;
        }
        if (!hashSet3.isEmpty() && !hashSet2.isEmpty()) {
            jj1.h("Both disallowed and allowed action type set cannot be defined.");
            throw null;
        }
        this.j = new HashSet(hashSet3);
        if (hashSet.size() <= i) {
            return;
        }
        jj1.h("Required action types exceeded max allowed actions");
        throw null;
    }

    public final void a(List list) {
        HashSet hashSet = this.i;
        Set hashSet2 = hashSet.isEmpty() ? Collections.EMPTY_SET : new HashSet(hashSet);
        Iterator it = list.iterator();
        int i = this.a;
        boolean z = this.b;
        byte b = this.c;
        int i2 = i;
        int i3 = z ? 1 : 0;
        int i4 = b;
        while (it.hasNext()) {
            Action action = (Action) it.next();
            HashSet hashSet3 = this.j;
            if (!hashSet3.isEmpty() && hashSet3.contains(Integer.valueOf(action.getType()))) {
                throw new IllegalArgumentException(Action.typeToString(action.getType()) + " is disallowed");
            }
            HashSet hashSet4 = this.k;
            if (!hashSet4.isEmpty() && !hashSet4.contains(Integer.valueOf(action.getType()))) {
                throw new IllegalArgumentException(Action.typeToString(action.getType()) + " is not allowed");
            }
            hashSet2.remove(Integer.valueOf(action.getType()));
            CarText title = action.getTitle();
            if (title != null && !title.isEmpty()) {
                i4--;
                if (i4 < 0) {
                    jj1.h(b2.k(b, "Action list exceeded max number of ", " actions with custom titles"));
                    return;
                }
                this.h.b(title);
            }
            i2--;
            if (i2 < 0) {
                jj1.h(b2.k(i, "Action list exceeded max number of ", " actions"));
                return;
            }
            if ((action.getFlags() & 1) != 0 && (i3 = i3 - 1) < 0) {
                jj1.h(b2.k(z ? 1 : 0, "Action list exceeded max number of ", " primary actions"));
                return;
            }
            if (this.d && action.getIcon() == null && !action.isStandard()) {
                jj1.h("Non-standard actions without an icon are disallowed");
                return;
            }
            boolean z2 = this.e;
            if (z2 && ((action.getBackgroundColor() == null || CarColor.DEFAULT.equals(action.getBackgroundColor())) && !action.isStandard())) {
                jj1.h("Non-standard actions without a background color are disallowed");
                return;
            }
            if (!z2 && !CarColor.DEFAULT.equals(action.getBackgroundColor()) && this.g && (action.getFlags() & 1) == 0) {
                jj1.h("Background color can only be set for primary actions");
                return;
            } else if (!this.f && action.getOnClickDelegate() != null && !action.isStandard()) {
                jj1.h("Setting a click listener for a custom action is disallowed");
                return;
            }
        }
        if (hashSet2.isEmpty()) {
            return;
        }
        StringBuilder sb = new StringBuilder();
        Iterator it2 = hashSet2.iterator();
        while (it2.hasNext()) {
            sb.append(Action.typeToString(((Integer) it2.next()).intValue()));
            sb.append(",");
        }
        v20.k(sb, "Missing required action types: ");
    }
}
