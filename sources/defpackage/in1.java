package defpackage;

import androidx.car.app.messaging.model.ConversationItem;
import androidx.car.app.model.Item;
import androidx.car.app.model.Row;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class in1 {
    public static final in1 MAP_ROW_LIST_CONSTRAINTS_ALLOW_SELECTABLE;
    public static final in1 ROW_LIST_CONSTRAINTS_CONSERVATIVE;
    public static final in1 ROW_LIST_CONSTRAINTS_FULL_LIST;
    public static final in1 ROW_LIST_CONSTRAINTS_PANE;

    @Deprecated
    public static final in1 ROW_LIST_CONSTRAINTS_ROUTE_PREVIEW;
    public static final in1 ROW_LIST_CONSTRAINTS_SIMPLE;
    public final byte a;
    public final gn1 b;
    public final boolean c;

    static {
        hn1 hn1Var = new hn1();
        hn1Var.b = gn1.UNCONSTRAINED;
        hn1Var.a = (byte) 0;
        hn1Var.b = gn1.ROW_CONSTRAINTS_CONSERVATIVE;
        hn1Var.c = false;
        in1 in1Var = new in1(hn1Var);
        ROW_LIST_CONSTRAINTS_CONSERVATIVE = in1Var;
        hn1 hn1Var2 = new hn1(in1Var);
        hn1Var2.a = (byte) 2;
        hn1Var2.b = gn1.ROW_CONSTRAINTS_PANE;
        hn1Var2.c = false;
        ROW_LIST_CONSTRAINTS_PANE = new in1(hn1Var2);
        hn1 hn1Var3 = new hn1(in1Var);
        gn1 gn1Var = gn1.ROW_CONSTRAINTS_SIMPLE;
        hn1Var3.b = gn1Var;
        ROW_LIST_CONSTRAINTS_SIMPLE = new in1(hn1Var3);
        hn1 hn1Var4 = new hn1(in1Var);
        hn1Var4.b = gn1Var;
        hn1Var4.c = true;
        ROW_LIST_CONSTRAINTS_ROUTE_PREVIEW = new in1(hn1Var4);
        hn1 hn1Var5 = new hn1(in1Var);
        hn1Var5.b = gn1Var;
        hn1Var5.c = true;
        MAP_ROW_LIST_CONSTRAINTS_ALLOW_SELECTABLE = new in1(hn1Var5);
        hn1 hn1Var6 = new hn1(in1Var);
        hn1Var6.b = gn1.ROW_CONSTRAINTS_FULL_LIST;
        hn1Var6.c = true;
        ROW_LIST_CONSTRAINTS_FULL_LIST = new in1(hn1Var6);
    }

    public in1(hn1 hn1Var) {
        this.a = hn1Var.a;
        this.b = hn1Var.b;
        this.c = hn1Var.c;
    }

    public final void a(List list) {
        Iterator it = list.iterator();
        while (it.hasNext()) {
            Item item = (Item) it.next();
            if (item instanceof Row) {
                this.b.a((Row) item);
            } else if (!(item instanceof ConversationItem)) {
                jj1.h("Unsupported item type: ".concat(item.getClass().getSimpleName()));
                return;
            }
        }
    }
}
