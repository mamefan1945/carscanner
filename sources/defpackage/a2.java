package defpackage;

import androidx.car.app.model.Action;
import androidx.car.app.model.ActionStrip;
import androidx.car.app.model.CarText;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a2 {
    public final ArrayList a = new ArrayList();
    public final HashSet b = new HashSet();

    public final void a(Action action) {
        Objects.requireNonNull(action);
        int type = action.getType();
        HashSet hashSet = this.b;
        if (type != 1 && hashSet.contains(Integer.valueOf(type))) {
            v20.k(action, "Duplicated action types are disallowed: ");
            return;
        }
        CarText title = action.getTitle();
        if (title != null) {
            zj.CONSERVATIVE.b(title);
        }
        hashSet.add(Integer.valueOf(type));
        this.a.add(action);
    }

    public final ActionStrip b() {
        if (!this.a.isEmpty()) {
            return new ActionStrip(this);
        }
        my1.k("Action strip must contain at least one action");
        return null;
    }
}
