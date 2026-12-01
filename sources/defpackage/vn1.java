package defpackage;

import androidx.constraintlayout.core.widgets.analyzer.ChainRun;
import androidx.constraintlayout.core.widgets.analyzer.Dependency;
import androidx.constraintlayout.core.widgets.analyzer.DependencyNode;
import androidx.constraintlayout.core.widgets.analyzer.WidgetRun;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vn1 {
    public static final int BASELINE = 2;
    public static final int END = 1;
    public static final int START = 0;
    public static int index;
    public WidgetRun a;
    public ArrayList b;
    public boolean dual;
    public int position;

    public static void a(WidgetRun widgetRun, int i) {
        DependencyNode dependencyNode;
        WidgetRun widgetRun2;
        DependencyNode dependencyNode2;
        WidgetRun widgetRun3;
        if (widgetRun.a.isTerminalWidget[i]) {
            ArrayList arrayList = widgetRun.start.f;
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                Dependency dependency = (Dependency) obj;
                if ((dependency instanceof DependencyNode) && (widgetRun3 = (dependencyNode2 = (DependencyNode) dependency).a) != widgetRun && dependencyNode2 == widgetRun3.start) {
                    if (widgetRun instanceof ChainRun) {
                        ArrayList arrayList2 = ((ChainRun) widgetRun).e;
                        int size2 = arrayList2.size();
                        int i3 = 0;
                        while (i3 < size2) {
                            Object obj2 = arrayList2.get(i3);
                            i3++;
                            a((WidgetRun) obj2, i);
                        }
                    } else if (!(widgetRun instanceof wh0)) {
                        widgetRun.a.isTerminalWidget[i] = false;
                    }
                    a(widgetRun3, i);
                }
            }
            ArrayList arrayList3 = widgetRun.end.f;
            int size3 = arrayList3.size();
            int i4 = 0;
            while (i4 < size3) {
                Object obj3 = arrayList3.get(i4);
                i4++;
                Dependency dependency2 = (Dependency) obj3;
                if ((dependency2 instanceof DependencyNode) && (widgetRun2 = (dependencyNode = (DependencyNode) dependency2).a) != widgetRun && dependencyNode == widgetRun2.start) {
                    if (widgetRun instanceof ChainRun) {
                        ArrayList arrayList4 = ((ChainRun) widgetRun).e;
                        int size4 = arrayList4.size();
                        int i5 = 0;
                        while (i5 < size4) {
                            Object obj4 = arrayList4.get(i5);
                            i5++;
                            a((WidgetRun) obj4, i);
                        }
                    } else if (!(widgetRun instanceof wh0)) {
                        widgetRun.a.isTerminalWidget[i] = false;
                    }
                    a(widgetRun2, i);
                }
            }
        }
    }

    public static long b(DependencyNode dependencyNode, long j) {
        WidgetRun widgetRun = dependencyNode.a;
        ArrayList arrayList = dependencyNode.f;
        if (widgetRun instanceof wh0) {
            return j;
        }
        int size = arrayList.size();
        long jMin = j;
        for (int i = 0; i < size; i++) {
            Dependency dependency = (Dependency) arrayList.get(i);
            if (dependency instanceof DependencyNode) {
                DependencyNode dependencyNode2 = (DependencyNode) dependency;
                if (dependencyNode2.a != widgetRun) {
                    jMin = Math.min(jMin, b(dependencyNode2, ((long) dependencyNode2.c) + j));
                }
            }
        }
        if (dependencyNode != widgetRun.end) {
            return jMin;
        }
        long wrapDimension = j - widgetRun.getWrapDimension();
        return Math.min(Math.min(jMin, b(widgetRun.start, wrapDimension)), wrapDimension - ((long) widgetRun.start.c));
    }

    public static long c(DependencyNode dependencyNode, long j) {
        WidgetRun widgetRun = dependencyNode.a;
        ArrayList arrayList = dependencyNode.f;
        if (widgetRun instanceof wh0) {
            return j;
        }
        int size = arrayList.size();
        long jMax = j;
        for (int i = 0; i < size; i++) {
            Dependency dependency = (Dependency) arrayList.get(i);
            if (dependency instanceof DependencyNode) {
                DependencyNode dependencyNode2 = (DependencyNode) dependency;
                if (dependencyNode2.a != widgetRun) {
                    jMax = Math.max(jMax, c(dependencyNode2, ((long) dependencyNode2.c) + j));
                }
            }
        }
        if (dependencyNode != widgetRun.start) {
            return jMax;
        }
        long wrapDimension = j + widgetRun.getWrapDimension();
        return Math.max(Math.max(jMax, c(widgetRun.end, wrapDimension)), wrapDimension - ((long) widgetRun.end.c));
    }
}
