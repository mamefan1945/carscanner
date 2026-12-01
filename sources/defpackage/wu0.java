package defpackage;

import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecKt;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wu0 implements vx1 {
    public final LinkedHashMap a;

    public wu0(byte b) {
        switch (b) {
            case 1:
                this.a = new LinkedHashMap();
                break;
            default:
                this.a = new LinkedHashMap(0, 0.75f, true);
                break;
        }
    }

    @Override // defpackage.vx1
    public sx1 c(WorkSpec workSpec) {
        int i = tx1.a;
        return e(WorkSpecKt.generationalId(workSpec));
    }

    @Override // defpackage.vx1
    public sx1 e(WorkGenerationalId workGenerationalId) {
        workGenerationalId.getClass();
        LinkedHashMap linkedHashMap = this.a;
        Object sx1Var = linkedHashMap.get(workGenerationalId);
        if (sx1Var == null) {
            sx1Var = new sx1(workGenerationalId);
            linkedHashMap.put(workGenerationalId, sx1Var);
        }
        return (sx1) sx1Var;
    }

    @Override // defpackage.vx1
    public boolean i(WorkGenerationalId workGenerationalId) {
        workGenerationalId.getClass();
        return this.a.containsKey(workGenerationalId);
    }

    @Override // defpackage.vx1
    public sx1 k(WorkGenerationalId workGenerationalId) {
        workGenerationalId.getClass();
        return (sx1) this.a.remove(workGenerationalId);
    }

    @Override // defpackage.vx1
    public List remove(String str) {
        str.getClass();
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        LinkedHashMap linkedHashMap2 = this.a;
        for (Map.Entry entry : linkedHashMap2.entrySet()) {
            if (im0.c(((WorkGenerationalId) entry.getKey()).getWorkSpecId(), str)) {
                linkedHashMap.put(entry.getKey(), entry.getValue());
            }
        }
        Iterator it = linkedHashMap.keySet().iterator();
        while (it.hasNext()) {
            linkedHashMap2.remove((WorkGenerationalId) it.next());
        }
        return uo.X(linkedHashMap.values());
    }
}
