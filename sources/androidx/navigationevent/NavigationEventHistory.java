package androidx.navigationevent;

import defpackage.im0;
import defpackage.ps0;
import defpackage.qw;
import defpackage.vo;
import defpackage.y40;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavigationEventHistory {
    public final NavigationEventInfo a;
    public final List b;
    public final List c;
    public final int d;
    public ps0 e;

    public NavigationEventHistory(NavigationEventInfo navigationEventInfo, List list, List list2, int i, int i2, qw qwVar) {
        this((i2 & 1) != 0 ? null : navigationEventInfo, (i2 & 2) != 0 ? y40.INSTANCE : list, (i2 & 4) != 0 ? y40.INSTANCE : list2, i);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || NavigationEventHistory.class != obj.getClass()) {
            return false;
        }
        NavigationEventHistory navigationEventHistory = (NavigationEventHistory) obj;
        return this.d == navigationEventHistory.d && im0.c(getMergedHistory(), navigationEventHistory.getMergedHistory());
    }

    public final int getCurrentIndex() {
        return this.d;
    }

    public final List<NavigationEventInfo> getMergedHistory() {
        ps0 ps0VarB = this.e;
        if (ps0VarB == null) {
            ps0 ps0VarF = vo.f();
            ps0VarF.addAll(this.b);
            NavigationEventInfo navigationEventInfo = this.a;
            if (navigationEventInfo != null) {
                ps0VarF.add(navigationEventInfo);
            }
            ps0VarF.addAll(this.c);
            ps0VarB = vo.b(ps0VarF);
            this.e = ps0VarB;
        }
        ps0VarB.getClass();
        return ps0VarB;
    }

    public final int hashCode() {
        return getMergedHistory().hashCode() + (this.d * 31);
    }

    public final String toString() {
        return "NavigationEventHistory(currentIndex=" + this.d + ", mergedHistory=" + getMergedHistory() + ')';
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavigationEventHistory(NavigationEventInfo navigationEventInfo, List<? extends NavigationEventInfo> list) {
        this(navigationEventInfo, list, null, 4, null);
        navigationEventInfo.getClass();
        list.getClass();
    }

    private NavigationEventHistory(NavigationEventInfo navigationEventInfo, List<? extends NavigationEventInfo> list, List<? extends NavigationEventInfo> list2, int i) {
        this.a = navigationEventInfo;
        this.b = list;
        this.c = list2;
        this.d = i;
    }

    public NavigationEventHistory() {
        this(null, null, null, -1, 7, null);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavigationEventHistory(NavigationEventInfo navigationEventInfo, List<? extends NavigationEventInfo> list, List<? extends NavigationEventInfo> list2) {
        this(navigationEventInfo, list, list2, list.size());
        navigationEventInfo.getClass();
        list.getClass();
        list2.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavigationEventHistory(NavigationEventInfo navigationEventInfo) {
        this(navigationEventInfo, null, null, 6, null);
        navigationEventInfo.getClass();
    }

    public NavigationEventHistory(NavigationEventInfo navigationEventInfo, List list, List list2, int i, qw qwVar) {
        this(navigationEventInfo, (i & 2) != 0 ? y40.INSTANCE : list, (i & 4) != 0 ? y40.INSTANCE : list2);
    }
}
